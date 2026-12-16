using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [Header("Targets")]
    public Transform[] targets; // Player characters
    public Transform[] opponentTargets; // Opponent characters (optional, auto-detected if empty)

    [Header("Distance & Framing Settings")]
    public float smoothSpeed = 0.125f;
    public float defaultCameraHeight = 2.23f;
    public float baseDistanceX = 9.2f;
    public float minDistanceX = 8.5f;
    public float maxDistanceX = 12.5f;
    public float distanceMultiplier = 0.25f;

    [Header("Pitch & Angles")]
    public float cameraPitch = 0f;

    private Transform cachedActivePlayer;
    private Transform cachedActiveOpponent;
    private bool initialSnapped = false;

    private float shakeTimer = 0f;
    private float shakeDuration = 0f;
    private float shakeIntensity = 0f;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Shake(float intensity = 0.16f, float duration = 0.12f)
    {
        if (intensity >= shakeIntensity || shakeTimer <= 0f)
        {
            shakeIntensity = intensity;
            shakeDuration = Mathf.Max(0.01f, duration);
            shakeTimer = shakeDuration;
        }
    }

    void Start()
    {
        // Enforce level arcade yaw and pitch
        transform.eulerAngles = new Vector3(cameraPitch, 270f, 0f);

        // Find initial targets and snap camera immediately to prevent start jumping
        FindActiveTargets();
        if (cachedActivePlayer != null)
        {
            transform.position = CalculateDesiredPosition();
            if (cachedActiveOpponent != null)
            {
                initialSnapped = true;
            }
        }
    }

    void LateUpdate()
    {
        FindActiveTargets();

        if (cachedActivePlayer == null)
            return;

        Vector3 desiredPosition = CalculateDesiredPosition();

        if (!initialSnapped && cachedActiveOpponent != null)
        {
            transform.position = desiredPosition;
            initialSnapped = true;
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        }

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(shakeTimer / shakeDuration);
            transform.position += Random.insideUnitSphere * (shakeIntensity * progress);
            if (shakeTimer <= 0f)
            {
                shakeIntensity = 0f;
            }
        }

        // Maintain fixed arcade rotation
        Vector3 rot = transform.eulerAngles;
        rot.x = cameraPitch;
        rot.y = 270f;
        rot.z = 0f;
        transform.eulerAngles = rot;
    }

    void FindActiveTargets()
    {
        // 1. Find active player
        if (cachedActivePlayer == null || !cachedActivePlayer.gameObject.activeInHierarchy)
        {
            cachedActivePlayer = null;
            if (targets != null)
            {
                foreach (Transform t in targets)
                {
                    if (t != null && t.gameObject.activeInHierarchy)
                    {
                        cachedActivePlayer = t;
                        break;
                    }
                }
            }
            if (cachedActivePlayer == null)
            {
                GameObject playerGroup = GameObject.Find("PlayerCharacters");
                if (playerGroup != null)
                {
                    foreach (Transform child in playerGroup.transform)
                    {
                        if (child.gameObject.activeInHierarchy)
                        {
                            cachedActivePlayer = child;
                            break;
                        }
                    }
                }
            }
        }

        // 2. Find active opponent
        if (cachedActiveOpponent == null || !cachedActiveOpponent.gameObject.activeInHierarchy)
        {
            cachedActiveOpponent = null;
            if (opponentTargets != null)
            {
                foreach (Transform t in opponentTargets)
                {
                    if (t != null && t.gameObject.activeInHierarchy)
                    {
                        cachedActiveOpponent = t;
                        break;
                    }
                }
            }
            if (cachedActiveOpponent == null)
            {
                GameObject oppGroup = GameObject.Find("OpponentCharacters");
                if (oppGroup != null)
                {
                    foreach (Transform child in oppGroup.transform)
                    {
                        if (child.gameObject.activeInHierarchy)
                        {
                            cachedActiveOpponent = child;
                            break;
                        }
                    }
                }
            }
        }
    }

    Vector3 CalculateDesiredPosition()
    {
        if (cachedActivePlayer != null && cachedActiveOpponent != null)
        {
            float midX = (cachedActivePlayer.position.x + cachedActiveOpponent.position.x) * 0.5f;
            float midZ = (cachedActivePlayer.position.z + cachedActiveOpponent.position.z) * 0.5f;
            float distanceZ = Mathf.Abs(cachedActivePlayer.position.z - cachedActiveOpponent.position.z);

            // Dynamic distance to keep both fighters comfortably in frame
            float dynamicDistanceX = Mathf.Clamp(baseDistanceX + (distanceZ - 8f) * distanceMultiplier, minDistanceX, maxDistanceX);

            float targetY = defaultCameraHeight;
            float avgY = (cachedActivePlayer.position.y + cachedActiveOpponent.position.y) * 0.5f;
            targetY += Mathf.Max(0f, avgY);

            return new Vector3(midX + dynamicDistanceX, targetY, midZ);
        }
        else if (cachedActivePlayer != null)
        {
            float targetZ = cachedActivePlayer.position.z + (cachedActivePlayer.position.z < 0 ? 3.5f : -3.5f);
            return new Vector3(cachedActivePlayer.position.x + baseDistanceX, defaultCameraHeight, targetZ);
        }

        return transform.position;
    }
}
