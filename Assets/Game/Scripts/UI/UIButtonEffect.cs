using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.06f;
    public float pressScale = 0.96f;
    public float animSpeed = 14f;
    public Color hoverTextColor = new Color(1f, 0.84f, 0f, 1f);

    private Vector3 baseScale = Vector3.one;
    private Vector3 targetScale = Vector3.one;
    private Text childText;
    private Color originalTextColor = Color.white;
    private bool initialized = false;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        if (initialized) return;
        initialized = true;
        baseScale = transform.localScale;
        targetScale = baseScale;
        childText = GetComponentInChildren<Text>(true);
        if (childText != null)
        {
            originalTextColor = childText.color;
        }
    }

    void OnEnable()
    {
        Init();
        transform.localScale = baseScale;
        targetScale = baseScale;
        if (childText != null)
        {
            childText.color = originalTextColor;
        }
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = baseScale * hoverScale;
        if (childText != null)
        {
            childText.color = hoverTextColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = baseScale;
        if (childText != null)
        {
            childText.color = originalTextColor;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = baseScale * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = baseScale * hoverScale;
    }

    public static void AttachToAllButtons(Transform root)
    {
        if (root == null) return;
        Button[] buttons = root.GetComponentsInChildren<Button>(true);
        foreach (Button btn in buttons)
        {
            if (btn != null && btn.GetComponent<UIButtonEffect>() == null)
            {
                btn.gameObject.AddComponent<UIButtonEffect>();
            }
        }
    }
}
