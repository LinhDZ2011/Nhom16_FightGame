using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightingController : MonoBehaviour
{
    [Header("Player Movement")]
    public float movementSpeed = 2f;
    public float rotationSpeed = 10f;
    private CharacterController characterController;
    private Animator animator;

    [Header("Player Fight")]
    public float attackCooldown = 0.5f;
    public int attackDamage = 5;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    public float dodgeDistance = 3f;
    public float attackRadius = 2.2f;
    public Transform[] opponents;
    private float lastAttackTime;
    private float damageMultiplier = 1f;
    private readonly int[] baseAttackDamages = { 5, 6, 8, 12 };

    [Header("Effects and sounds")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;

    public AudioClip[] hitSounds;
    public AudioClip[] whooshSounds;
    public AudioClip[] blockSounds;
    public AudioClip dodgeSound;
    public AudioClip finisherSound;

    [Header("Health & Rage")]
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;
    public bool isBlocking { get; private set; }
    public float rageMeter { get; private set; } = 0f;

    void Awake()
    {
        ApplyCharacterStats();
        currentHealth = maxHealth;
        try
        {
            if (healthBar != null)
            {
                healthBar.GiveFullHealth(currentHealth);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("HealthBar init: " + ex.Message);
        }
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void ApplyCharacterStats()
    {
        string upper = gameObject.name.ToUpper();
        if (upper.Contains("HWORANG"))
        {
            movementSpeed = 2.5f;
            attackCooldown = 0.42f;
            maxHealth = 100;
            damageMultiplier = 1.0f;
        }
        else if (upper.Contains("KING"))
        {
            movementSpeed = 1.85f;
            attackCooldown = 0.58f;
            maxHealth = 120;
            damageMultiplier = 1.25f;
        }
        else if (upper.Contains("EDDY"))
        {
            movementSpeed = 2.65f;
            attackCooldown = 0.40f;
            maxHealth = 95;
            damageMultiplier = 0.95f;
        }
    }

    void Start()
    {
        if (healthBar == null)
        {
            GameObject hbObj = GameObject.Find("PlayerHealthBar");
            if (hbObj != null)
            {
                healthBar = hbObj.GetComponent<HealthBar>();
                if (healthBar != null)
                {
                    healthBar.GiveFullHealth(currentHealth);
                }
            }
        }
        FindOpponentsIfEmpty();
        LoadDefaultExtraSounds();
    }

    void LoadDefaultExtraSounds()
    {
        if (whooshSounds == null || whooshSounds.Length == 0)
        {
            whooshSounds = new AudioClip[]
            {
                Resources.Load<AudioClip>("Audio/kick_short_whoosh_12"),
                Resources.Load<AudioClip>("Audio/punch_short_whoosh_16")
            };
        }
        if (blockSounds == null || blockSounds.Length == 0)
        {
            blockSounds = new AudioClip[]
            {
                Resources.Load<AudioClip>("Audio/block_medium_09"),
                Resources.Load<AudioClip>("Audio/block_small_69")
            };
        }
        if (dodgeSound == null)
        {
            dodgeSound = Resources.Load<AudioClip>("Audio/somersalt_01");
        }
        if (finisherSound == null)
        {
            finisherSound = Resources.Load<AudioClip>("Audio/fire_punch_finisher_06");
        }
    }

    void PlayRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position);
    }

    void FindOpponentsIfEmpty()
    {
        if (opponents == null || opponents.Length == 0 || opponents[0] == null)
        {
            GameObject oppGroup = GameObject.Find("OpponentCharacters");
            if (oppGroup != null)
            {
                List<Transform> list = new List<Transform>();
                foreach (Transform child in oppGroup.transform)
                {
                    list.Add(child);
                }
                opponents = list.ToArray();
            }
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f || currentHealth <= 0 || (MatchManager.Instance != null && !MatchManager.Instance.IsRoundActive))
        {
            isBlocking = false;
            if (animator != null) animator.SetBool("Walking", false);
            return;
        }

        isBlocking = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.LeftShift);
        if (isBlocking)
        {
            if (animator != null) animator.SetBool("Walking", false);
            return;
        }

        PerformMovement();
        PerformDodgeFront();

        if ((Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.F)) && rageMeter >= 100f)
        {
            PerformFinisher();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            PerformAttack(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            PerformAttack(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            PerformAttack(2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            PerformAttack(3);
        }
    }

    void PerformMovement()
    {
        float horizontalInput;
        float verticalInput;

        bool is2P = PlayerPrefs.GetInt("GameMode", 0) == 1;
        if (is2P)
        {
            horizontalInput = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
            verticalInput = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
        }
        else
        {
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");
        }

        Vector3 movement = new Vector3(-verticalInput, 0f, horizontalInput);
        if (movement.sqrMagnitude > 1f) movement.Normalize();

        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            if (animator != null) animator.SetBool("Walking", true);
        }
        else
        {
            if (animator != null) animator.SetBool("Walking", false);
        }

        if (characterController != null)
        {
            characterController.Move(movement * movementSpeed * Time.deltaTime);
        }
    }

    void PerformAttack(int attackIndex)
    {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            if (animator != null && attackAnimations != null && attackIndex >= 0 && attackIndex < attackAnimations.Length)
            {
                animator.Play(attackAnimations[attackIndex]);
            }
            PlayRandomClip(whooshSounds);
            TriggerAttackParticle(attackIndex);

            int baseDmg = (attackIndex >= 0 && attackIndex < baseAttackDamages.Length) ? baseAttackDamages[attackIndex] : attackDamage;
            int damage = Mathf.Max(1, Mathf.RoundToInt(baseDmg * damageMultiplier));
            lastAttackTime = Time.time;

            float knockStrength = attackIndex >= 2 ? 0.55f : 0.25f;
            DealDamageToOpponents(damage, false, knockStrength);
        }
    }

    void PerformFinisher()
    {
        rageMeter = 0f;
        lastAttackTime = Time.time;
        if (animator != null && attackAnimations != null && attackAnimations.Length > 0)
        {
            animator.Play(attackAnimations[attackAnimations.Length - 1]);
        }
        if (finisherSound != null)
        {
            AudioSource.PlayClipAtPoint(finisherSound, transform.position);
        }
        Attack4Effect();
        if (CameraController.Instance != null)
        {
            CameraController.Instance.Shake(0.32f, 0.24f);
        }
        int finisherDamage = Mathf.RoundToInt(24 * damageMultiplier);
        DealDamageToOpponents(finisherDamage, true, 1.15f);
    }

    void DealDamageToOpponents(int damage, bool isFinisher, float knockStrength)
    {
        FindOpponentsIfEmpty();
        if (opponents == null) return;

        foreach (Transform opponent in opponents)
        {
            if (opponent == null || !opponent.gameObject.activeInHierarchy) continue;

            Vector3 toOpp = opponent.position - transform.position;
            toOpp.y = 0f;
            float dist = toOpp.magnitude;
            bool facing = dist < 0.85f || (toOpp.sqrMagnitude > 0.001f && Vector3.Dot(transform.forward, toOpp.normalized) > 0.15f);

            if (dist <= attackRadius && facing)
            {
                OpponentAI opponentAI = opponent.GetComponent<OpponentAI>();
                if (opponentAI != null)
                {
                    Vector3 knock = toOpp.sqrMagnitude > 0.001f ? toOpp.normalized * knockStrength : transform.forward * knockStrength;
                    opponentAI.StartCoroutine(opponentAI.PlayHitDamageAnimation(damage, isFinisher, knock));
                    AddRage(15f);
                    if (MatchManager.Instance != null)
                    {
                        MatchManager.Instance.RegisterPlayerHit();
                    }
                }
            }
        }
    }

    void TriggerAttackParticle(int attackIndex)
    {
        if (attackIndex == 0) Attack1Effect();
        else if (attackIndex == 1) Attack2Effect();
        else if (attackIndex == 2) Attack3Effect();
        else if (attackIndex == 3) Attack4Effect();
    }

    void PerformDodgeFront()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (animator != null)
            {
                animator.Play("DodgeFrontAnimation");
            }
            if (dodgeSound != null)
            {
                AudioSource.PlayClipAtPoint(dodgeSound, transform.position);
            }

            Vector3 dodgeDirection = transform.forward * dodgeDistance;
            dodgeDirection.y = 0f;

            if (characterController != null)
            {
                characterController.Move(dodgeDirection);
            }
        }
    }

    public void AddRage(float amount)
    {
        rageMeter = Mathf.Clamp(rageMeter + amount, 0f, 100f);
    }

    public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return PlayHitDamageAnimation(takeDamage, false, Vector3.zero);
    }

    public IEnumerator PlayHitDamageAnimation(int takeDamage, bool isFinisher, Vector3 knockback)
    {
        yield return new WaitForSeconds(0.5f);

        if (currentHealth <= 0 || (MatchManager.Instance != null && !MatchManager.Instance.IsRoundActive))
            yield break;

        if (isBlocking)
        {
            PlayRandomClip(blockSounds);
        }
        else
        {
            PlayRandomClip(hitSounds);
        }

        int finalDamage = isBlocking ? Mathf.Max(1, Mathf.RoundToInt(takeDamage * 0.25f)) : takeDamage;
        currentHealth = Mathf.Max(0, currentHealth - finalDamage);
        AddRage(10f);

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }

        if (!isBlocking && knockback.sqrMagnitude > 0.0001f && characterController != null)
        {
            knockback.y = 0f;
            characterController.Move(knockback);
        }

        if (MatchManager.Instance != null)
        {
            MatchManager.Instance.ShowDamagePopup(transform.position, finalDamage, isBlocking, isFinisher);
        }

        if (currentHealth <= 0)
        {
            if (CameraController.Instance != null) CameraController.Instance.Shake(0.28f, 0.22f);
            Die();
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.NotifyFighterKO(true);
            }
            yield break;
        }

        if (CameraController.Instance != null)
        {
            CameraController.Instance.Shake(isBlocking ? 0.06f : (isFinisher ? 0.26f : 0.14f), isBlocking ? 0.08f : 0.12f);
        }

        if (!isBlocking && animator != null)
        {
            animator.Play("HitDamageAnimation");
        }
    }

    public void ResetForNewRound(Vector3 pos, Quaternion rot)
    {
        StopAllCoroutines();
        currentHealth = maxHealth;
        isBlocking = false;
        rageMeter = 0f;
        if (healthBar != null)
        {
            healthBar.GiveFullHealth(currentHealth);
        }
        if (characterController != null)
        {
            characterController.enabled = false;
            transform.position = pos;
            transform.rotation = rot;
            characterController.enabled = true;
        }
        else
        {
            transform.position = pos;
            transform.rotation = rot;
        }
        if (animator != null)
        {
            animator.SetBool("Walking", false);
        }
    }

    void Die()
    {
        Debug.Log("Player died.");
    }

    public void Attack1Effect()
    {
        if (attack1Effect != null) attack1Effect.Play();
    }
    public void Attack2Effect()
    {
        if (attack2Effect != null) attack2Effect.Play();
    }
    public void Attack3Effect()
    {
        if (attack3Effect != null) attack3Effect.Play();
    }
    public void Attack4Effect()
    {
        if (attack4Effect != null) attack4Effect.Play();
    }
}
