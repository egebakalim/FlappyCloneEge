
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private RectTransform rectTransform;

    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        Rect safeArea = Screen.safeArea;

        Vector2Int screenSize = new Vector2Int(
            Screen.width,
            Screen.height
        );

        if (screenSize.x <= 0 || screenSize.y <= 0)
            return;

        if (safeArea == lastSafeArea &&
            screenSize == lastScreenSize)
        {
            return;
        }

        ApplySafeArea(safeArea, screenSize);

        lastSafeArea = safeArea;
        lastScreenSize = screenSize;
    }

    private void ApplySafeArea(
        Rect safeArea,
        Vector2Int screenSize
    )
    {
        Vector2 anchorMin = safeArea.min;
        Vector2 anchorMax = safeArea.max;

        anchorMin.x /= screenSize.x;
        anchorMin.y /= screenSize.y;

        anchorMax.x /= screenSize.x;
        anchorMax.y /= screenSize.y;

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }
}
