using UnityEngine;
using UnityEngine.EventSystems;

namespace LastOne
{
    /// <summary>Attach to a UI joystick background. Set its handle reference in the Inspector.</summary>
    public sealed class MobileGameInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public static Vector2 Move { get; private set; }
        [SerializeField] private RectTransform handle;
        [SerializeField, Min(10f)] private float handleRange = 55f;
        private RectTransform rect;

        private void Awake() => rect = transform as RectTransform;

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (rect == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;
            Vector2 half = rect.rect.size * 0.5f;
            Vector2 normalized = new Vector2(local.x / Mathf.Max(half.x, 1f), local.y / Mathf.Max(half.y, 1f));
            Move = Vector2.ClampMagnitude(normalized, 1f);
            if (handle != null) handle.anchoredPosition = Move * handleRange;
        }

        public void OnPointerUp(PointerEventData eventData) => ResetInput();

        private void OnDisable() => ResetInput();

        private void ResetInput()
        {
            Move = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}
