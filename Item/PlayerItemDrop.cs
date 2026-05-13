using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : ItemDrop
{
    [Header("Player's drop")]
    [SerializeField] private float chanceToLooseItems;
    [SerializeField] private float chanceToLooseMaterials;

    public override void GenerateDrop()
    {
        Inventory inventory = Inventory.Instance;


        // 先判断自身是否有效
        if (this == null || gameObject == null)
        {
            Debug.LogWarning("PlayerItemDrop所在对象已销毁，无法执行掉落");
            return;
        }

        // 判断Inventory单例是否有效
        if (Inventory.Instance == null)
        {
            Debug.LogError("Inventory单例为空！");
            return;
        }


        List<InventoryItem> itemToUnequip = new List<InventoryItem>();
        List<InventoryItem> materialsToLoose = new List<InventoryItem>();

        if(itemToUnequip != null)
        {
            DropEquipment(inventory, itemToUnequip);

        }

        if (materialsToLoose != null)
        {
            DropItem(inventory, materialsToLoose);

        }

    }

    private void DropItem(Inventory inventory, List<InventoryItem> materialsToLoose)
    {
        foreach (InventoryItem item in inventory.GetStashList())
        {
            if (item == null || item.data == null) continue;

            if (Random.Range(0, 100) <= chanceToLooseMaterials)
            {
                DropItem(item.data);
                materialsToLoose.Add(item);
            }
        }
        for (int i = 0; i < materialsToLoose.Count; i++)
        {
            inventory.RemoveItem(materialsToLoose[i].data);

        }
    }

    private void DropEquipment(Inventory inventory, List<InventoryItem> itemToUnequip)
    {
        foreach (InventoryItem item in inventory.GetEquipmentList())
        {
            if (item == null || item.data == null) continue;

            if (Random.Range(0, 100) <= chanceToLooseItems)
            {
                DropItem(item.data);
                itemToUnequip.Add(item);
            }
        }
        for (int i = 0; i < itemToUnequip.Count; i++)
        {
            inventory.UnequipItem(itemToUnequip[i].data as ItemData_Equipment);
            
        }
    }
}
