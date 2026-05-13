using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_CraftList : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Transform craftSlotParent;
    [SerializeField] private GameObject carftSlotPrefab;
    [SerializeField] private List<ItemData_Equipment> craftEquipment;

    [SerializeField] private bool isDefaultTab;  // 只有默认页签勾选

    private void Start()
    {
        // 如果这是默认页签，先刷新自己的列表，再设置制作窗口
        if (isDefaultTab)
        {
            SetupCraftList();
            SetupDefaultCraftWindow();
        }
    }

    public void SetupCraftList()
    {
        for (int i = 0; i < craftSlotParent.childCount; i++)
        {
            Destroy(craftSlotParent.GetChild(i).gameObject);
        }

        for (int i = 0; i < craftEquipment.Count; i++)
        {
            GameObject newSlot = Instantiate(carftSlotPrefab, craftSlotParent);
            newSlot.GetComponent<UI_CraftSlot>().SetupCraftSlot(craftEquipment[i]);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetupCraftList();
        // 点击页签时也可以更新制作窗口为当前页签第一个物品
        SetupDefaultCraftWindow();
    }

    public void SetupDefaultCraftWindow()
    {
        if (craftEquipment.Count > 0 && craftEquipment[0] != null)
            GetComponentInParent<UI>().craftWindow.SetupCraftWindow(craftEquipment[0]);
    }
}