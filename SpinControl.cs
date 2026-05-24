using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SpinControl : MonoBehaviour, IDragHandler
{
    public RectTransform spinMarker;
    public Vector2 spinOutput;
    private float radius = 50f;

    public void OnDrag(PointerEventData eventData) {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(GetComponent<RectTransform>(), eventData.position, eventData.pressEventCamera, out localPoint);
        if (localPoint.magnitude > radius) localPoint = localPoint.normalized * radius;
        spinMarker.localPosition = localPoint;
        spinOutput = localPoint / radius;
    }
}
