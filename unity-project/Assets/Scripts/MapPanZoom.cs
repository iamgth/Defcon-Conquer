using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MapPanZoom : MonoBehaviour, IBeginDragHandler, IDragHandler, IScrollHandler
{
    private RectTransform mapRect;
    private RectTransform viewportRect;
    private Canvas parentCanvas;
    private float zoom = 1f;

    public void Configure(RectTransform map, RectTransform viewport, Canvas canvas)
    {
        mapRect = map;
        viewportRect = viewport;
        parentCanvas = canvas;
        ResetView();
    }

    public void ResetView()
    {
        if (mapRect == null) return;
        zoom = 1f;
        mapRect.localScale = Vector3.one;
        mapRect.anchoredPosition = Vector2.zero;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (mapRect == null) return;
        float scaleFactor = parentCanvas != null ? parentCanvas.scaleFactor : 1f;
        mapRect.anchoredPosition += eventData.delta / scaleFactor;
        ClampPosition();
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (mapRect == null) return;
        float direction = Mathf.Sign(eventData.scrollDelta.y);
        if (direction == 0f) return;
        zoom = Mathf.Clamp(zoom * (direction > 0f ? 1.2f : 1f / 1.2f), 1f, 5f);
        mapRect.localScale = Vector3.one * zoom;
        ClampPosition();
    }

    private void ClampPosition()
    {
        Vector2 mapSize = Vector2.Scale(mapRect.rect.size, mapRect.localScale);
        Vector2 viewportSize = viewportRect.rect.size;
        Vector2 maximumOffset = Vector2.Max(Vector2.zero, (mapSize - viewportSize) * 0.5f);
        Vector2 position = mapRect.anchoredPosition;
        position.x = Mathf.Clamp(position.x, -maximumOffset.x, maximumOffset.x);
        position.y = Mathf.Clamp(position.y, -maximumOffset.y, maximumOffset.y);
        mapRect.anchoredPosition = position;
    }
}
