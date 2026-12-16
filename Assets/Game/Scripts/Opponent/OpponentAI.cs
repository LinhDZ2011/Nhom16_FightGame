using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpponentAI : MonoBehaviour
{
    [Header("Opponent Movement")]
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    public CharacterController characterController;
    public Animator animator;

    [Header("Opponent Fight")]
    public float attackCooldown = 2.6f;
    public int attackDamage = 5;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    public float dodgeDistance = 2f;
    public int attackCount = 0;
    public int randomNumber;
    public float attackRadius = 2f;
    public FightingController[] fightingController;
    public Transform[] players;
    public bool isTakingDamage;
    private float lastAttackTime;

    [Header("Effects and sounds")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;

    public AudioClip[] hitSounds;
    public AudioClip[] whooshSounds;
    public AudioClip[] blockSounds;
    public AudioClip finisherHitSound;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;
    public bool isBlocking { get; private set; }
    public bool isPlayer2Mode { get; private set; } = false;

    private float lastDodgeTime = -10f;
    private float dodgeCooldown = 4.5f;
    private float blockTimer = 0f;
    private float aiBlockChance = 0.20f;
    private float aiDodgeChance = 0.20f;

    void Awake()
    {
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
        createRandomNumber();
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Start()
    {
        isPlayer2Mode = PlayerPrefs.GetInt("GameMode", 0) == 1;
        ApplyDifficultySettings();

        if (healthBar == null)
        {
            GameObject hbObj = GameObject.Find("OpponentHealthBar");
            if (hbObj != null)
            {
                healthBar = hbObj.GetComponent<HealthBar>();
                if (healthBar != null)
                {
                    healthBar.GiveFullHealth(currentHealth);
                }
            }
        }
        FindPlayersIfEmpty();
        LoadDefaultExtraSounds();
    }

    void ApplyDifficultySettings()
    {
        if (isPlayer2Mode)
        {
            movementSpeed = 2.2f;
            attackCooldown = 0.48f;
            attackDamage = 6;
            return;
        }

        int diff = PlayerPrefs.GetInt("AIDifficulty", 1);
        if (diff == 0) // EASY
        {
            movementSpeed = 0.85f;
            attackCooldown = 3.6f;
            attackDamage = 4;
            aiBlockChance = 0.10f;
            aiDodgeChance = 0.10f;
        }
        else if (diff == 2) // HARD
        {
            movementSpeed = 1.50f;
            attackCooldown = 1.75f;
            attackDamage = 7;
            aiBlockChance = 0.30f;
            aiDodgeChance = 0.25f;
        }
        else // NORMAL
        {
            movementSpeed = 1.15f;
            attackCooldown = 2.6f;
            attackDamage = 5;
            aiBlockChance = 0.20f;
            aiDodgeChance = 0.20f;
        }
    }

    void LoadDefaultExtraSounds()
    {
        if (whooshSounds == null || whooshSounds.Length == 0)
        {
            whooshSounds = new AudioClip[]
            {
                Resources.Load<AudioClip>("Audio/kick_long_whoosh_19"),
                Resources.Load<AudioClip>("Audio/punch_long_whoosh_21")
            };
        }
        if (blockSounds == null || blockSounds.Length == 0)
        {
            blockSounds = new AudioClip[]
            {
                Resources.Load<AudioClip>("Audio/block_medium_25"),
                Resources.Load<AudioClip>("Audio/block_small_73")
            };
        }
        if (finisherHitSound == null)
        {
            finisherHitSound = Resources.Load<AudioClip>("Audio/face_hit_finisher_19");
        }
    }

    void PlayRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position);
    }

    void FindPlayersIfEmpty()
    {
        if (players == null || players.Length == 0 || players[0] == null)
        {
            GameObject plyGroup = GameObject.Find("PlayerCharacters");
            if (plyGroup != null)
            {
                List<Transform> plyList = new List<Transform>();
                List<FightingController> fcList = new List<FightingController>();
                foreach (Transform child in plyGroup.transform)
                {
                    plyList.Add(child);
                    FightingController fc = child.GetComponent<FightingController>();
                    if (fc != null) fcList.Add(fc);
                }
                players = plyList.ToArray();
                fightingController = fcList.ToArray();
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

        FindPlayersIfEmpty();

        if (isPlayer2Mode)
        {
            UpdatePlayer2Controls();
            return;
        }

        if (blockTimer > 0f)
        {
            blockTimer -= Time.deltaTime;
            if (blockTimer <= 0f)
            {
                isBlocking = false;
            }
        }

        if (fightingController == null || players == null)
            return;

        for (int i = 0; i < fightingController.Length; i++)
        {
            if (i >= players.Length || players[i] == null || fightingController[i] == null)
                continue;

            if (players[i].gameObject.activeSelf && Vector3.Distance(transform.position, players[i].position) <= attackRadius)
            {
                if (animator != null)
                {
                    animator.SetBool("Walking", false);
                }

                Vector3 lookDir = players[i].position - transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), rotationSpeed * Time.deltaTime);
                }

                if (isBlocking)
                    continue;

                if (Time.time - lastAttackTime > attackCooldown)
                {
                    lastAttackTime = Time.time;

                    float roll = Random.value;
                    if (roll < aiDodgeChance && Time.time - lastDodgeTime > dodgeCooldown)
                    {
                        lastDodgeTime = Time.time;
                        PerformDodgeFront();
                    }
                    else if (roll < aiDodgeChance + aiBlockChance)
                    {
                        isBlocking = true;
                        blockTimer = 0.85f;
                    }
                    else
                    {
                        int randomAttackIndex = Random.Range(0, attackAnimations.Length);
                        if (!isTakingDamage)
                        {
                            PerformAttack(randomAttackIndex);
                            fightingController[i].StartCoroutine(fightingController[i].PlayHitDamageAnimation(attackDamage, false, lookDir.normalized * 0.25f));
                        }
                    }
                }
            }
            else
            {
                if (players[i].gameObject.activeSelf)
                {
                    isBlocking = false;
                    Vector3 direction = players[i].position - transform.position;
                    direction.y = 0f;
                    if (direction.sqrMagnitude > 0.0001f)
                    {
                        direction.Normalize();
                    }

                    if (characterController != null)
                    {
                        Vector3 move = direction * movementSpeed;
                        move.y = 0f;
                        characterController.Move(move * Time.deltaTime);
                    }

                    if (direction != Vector3.zero)
                    {
                        Quaternion targetRotation = Quaternion.LookRotation(direction);
                        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                    }

                    if (animator != null)
                    {
                        animator.SetBool("Walking", true);
                    }
                }
            }
        }
    }

    void UpdatePlayer2Controls()
    {
        isBlocking = Input.GetKey(KeyCode.RightShift);
        if (isBlocking)
        {
            if (animator != null) animator.SetBool("Walking", false);
            return;
        }

        float h = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        float v = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
        Vector3 movement = new Vector3(-v, 0f, h);
        if (movement.sqrMagnitude > 1f) movement.Normalize();

        if (movement != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), rotationSpeed * Time.deltaTime);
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

        if (Input.GetKeyDown(KeyCode.RightControl) || Input.GetKeyDown(KeyCode.Slash))
        {
            PerformDodgeFront();
        }

        int p2Attack = -1;
        if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.Keypad1)) p2Attack = 0;
        else if (Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.Keypad2)) p2Attack = 1;
        else if (Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.Keypad3)) p2Attack = 2;
        else if (Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Keypad4)) p2Attack = 3;

        if (p2Attack >= 0 && Time.time - lastAttackTime > attackCooldown)
        {
            PerformAttack(p2Attack);
            int[] p2Damages = { 5, 6, 8, 12 };
            int dmg = p2Damages[p2Attack];
            if (fightingController != null && players != null)
            {
                for (int i = 0; i < fightingController.Length; i++)
                {
                    if (i < players.Length && players[i] != null && players[i].gameObject.activeInHierarchy && fightingController[i] != null)
                    {
                        Vector3 toPly = players[i].position - transform.position;
                        toPly.y = 0f;
                        if (toPly.magnitude <= attackRadius)
                        {
                            fightingController[i].StartCoroutine(fightingController[i].PlayHitDamageAnimation(dmg, false, toPly.normalized * (p2Attack >= 2 ? 0.5f : 0.25f)));
                        }
                    }
                }
            }
        }
    }

    void PerformAttack(int attackIndex)
    {
        if (animator != null && attackAnimations != null && attackIndex >= 0 && attackIndex < attackAnimations.Length)
        {
            animator.Play(attackAnimations[attackIndex]);
        }
        PlayRandomClip(whooshSounds);
        if (attackIndex == 0) Attack1Effect();
        else if (attackIndex == 1) Attack2Effect();
        else if (attackIndex == 2) Attack3Effect();
        else if (attackIndex == 3) Attack4Effect();

        lastAttackTime = Time.time;
    }

    void PerformDodgeFront()
    {
        if (animator != null)
        {
            animator.Play("DodgeFrontAnimation");
        }

        Vector3 dodgeDirection = -transform.forward * dodgeDistance;
        dodgeDirection.y = 0f;

        if (characterController != null)
        {
            characterController.Move(dodgeDirection);
        }
    }

    void createRandomNumber()
    {
        randomNumber = Random.Range(1, attackCount + 1);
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
        else if (isFinisher && finisherHitSound != null)
        {
            AudioSource.PlayClipAtPoint(finisherHitSound, transform.position);
        }
        else
        {
            PlayRandomClip(hitSounds);
        }

        int finalDamage = isBlocking ? Mathf.Max(1, Mathf.RoundToInt(takeDamage * 0.25f)) : takeDamage;
        currentHealth = Mathf.Max(0, currentHealth - finalDamage);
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
                MatchManager.Instance.NotifyFighterKO(false);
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
        blockTimer = 0f;
        isTakingDamage = false;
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
        Debug.Log("Opponent died.");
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
