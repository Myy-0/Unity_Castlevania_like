using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemTypeText;
    [SerializeField] private TextMeshProUGUI itemDescription;

    [Header("Position Settings")]
    [SerializeField] private Vector2 offset = new Vector2(20f, -20f);
    [SerializeField] private float edgePadding = 5f;

    private RectTransform tooltipRect;
    private Canvas canvas;

    private void Awake()
    {
        tooltipRect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void ShowToolTip(ItemData_Equipment item)
    {
        if (item == null)
            return;

        itemNameText.text = item.itemName;
        itemTypeText.text = item.equipmentTpye.ToString();
        itemDescription.text = item.GetDescription();

        gameObject.SetActive(true);
    }

    private void LateUpdate()
    {
        if (!gameObject.activeSelf)
            return;

        Vector2 mousePos = Input.mousePosition;

        // 获取工具提示的大小
        Vector2 tooltipSize = tooltipRect.rect.size * canvas.scaleFactor;

        // 计算默认位置（鼠标右下方）
        Vector2 position = mousePos + offset;

        // 确保工具提示不超出屏幕
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        // 右边界检查
        if (position.x + tooltipSize.x > screenWidth - edgePadding)
        {
            position.x = mousePos.x - offset.x - tooltipSize.x;
        }

        // 上边界检查
        if (position.y + tooltipSize.y > screenHeight - edgePadding)
        {
            position.y = mousePos.y - offset.y - tooltipSize.y;
        }

        // 左边界检查
        if (position.x < edgePadding)
        {
            position.x = edgePadding;
        }

        // 下边界检查
        if (position.y < tooltipSize.y + edgePadding)
        {
            position.y = tooltipSize.y + edgePadding;
        }

        // 世界坐标转换
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            tooltipRect.position = position;
        }
        else
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                position,
                canvas.worldCamera,
                out Vector2 localPoint
            );
            tooltipRect.localPosition = localPoint;
        }
    }

    public void HideToolTip() => gameObject.SetActive(false);
}