using UnityEngine;
using UnityEngine.EventSystems;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float pressedScale = 0.95f;
    [SerializeField] private float speed = 12f;

    private Vector3 baseScale;
    private float target = 1f;
    private bool hovering;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        hovering = false;
        target = 1f;
        transform.localScale = baseScale;
    }

    void Update()
    {
        float current = transform.localScale.x / baseScale.x;
        float next = Mathf.Lerp(current, target, Mathf.Clamp01(speed * Time.unscaledDeltaTime));
        transform.localScale = baseScale * next;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
        target = hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        target = 1f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        target = pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        target = hovering ? hoverScale : 1f;
    }
}