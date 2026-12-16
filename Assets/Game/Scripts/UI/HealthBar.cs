using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthBarSlider;

    private RectTransform trailRect;
    private float targetNormalized = 1f;
    private float currentTrailNormalized = 1f;
    private float trailHoldTimer = 0f;
    private bool trailInitialized = false;

    void Awake()
    {
        InitializeTrail();
    }

    void InitializeTrail()
    {
        if (trailInitialized || healthBarSlider == null || healthBarSlider.fillRect == null)
            return;

        trailInitialized = true;
        RectTransform fillRt = healthBarSlider.fillRect;
        Transform fillParent = fillRt.parent;
        if (fillParent == null) return;

        GameObject trailObj = new GameObject("DamageTrail");
        trailObj.transform.SetParent(fillParent, false);
        trailObj.transform.SetSiblingIndex(fillRt.GetSiblingIndex());

        trailRect = trailObj.AddComponent<RectTransform>();
        trailRect.anchorMin = new Vector2(0f, 0f);
        trailRect.anchorMax = new Vector2(1f, 1f);
        trailRect.offsetMin = Vector2.zero;
        trailRect.offsetMax = Vector2.zero;

        Image trailImg = trailObj.AddComponent<Image>();
        trailImg.color = new Color(1f, 0.85f, 0.2f, 0.92f);
        trailImg.raycastTarget = false;
    }

    void Update()
    {
        if (trailRect == null) return;

        if (currentTrailNormalized > targetNormalized)
        {
            if (trailHoldTimer > 0f)
            {
                trailHoldTimer -= Time.unscaledDeltaTime;
            }
            else
            {
                currentTrailNormalized = Mathf.MoveTowards(currentTrailNormalized, targetNormalized, Time.unscaledDeltaTime * 0.55f);
                ApplyTrailFill(currentTrailNormalized);
            }
        }
    }

    void ApplyTrailFill(float normalized)
    {
        if (trailRect == null) return;
        float n = Mathf.Clamp01(normalized);
        if (healthBarSlider != null && healthBarSlider.direction == Slider.Direction.RightToLeft)
        {
            trailRect.anchorMin = new Vector2(1f - n, 0f);
            trailRect.anchorMax = new Vector2(1f, 1f);
        }
        else
        {
            trailRect.anchorMin = new Vector2(0f, 0f);
            trailRect.anchorMax = new Vector2(n, 1f);
        }
        trailRect.offsetMin = Vector2.zero;
        trailRect.offsetMax = Vector2.zero;
    }

    public void GiveFullHealth(float health)
    {
        InitializeTrail();
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = health;
            healthBarSlider.value = health;
        }
        targetNormalized = 1f;
        currentTrailNormalized = 1f;
        trailHoldTimer = 0f;
        ApplyTrailFill(1f);
    }

    public void SetHealth(float health)
    {
        InitializeTrail();
        if (healthBarSlider != null)
        {
            healthBarSlider.value = health;
            targetNormalized = healthBarSlider.maxValue > 0f ? Mathf.Clamp01(health / healthBarSlider.maxValue) : 0f;
            if (targetNormalized < currentTrailNormalized)
            {
                trailHoldTimer = 0.25f;
            }
            else
            {
                currentTrailNormalized = targetNormalized;
                ApplyTrailFill(currentTrailNormalized);
            }
        }
    }
}
