using UnityEngine;

public class Inventory : MonoBehaviour
{
    private Item[] items = new Item[20];
    private int itemCount = 0;
    

    public void AddItem(Item item)
{
    if (itemCount < items.Length)
    {
        items[itemCount] = item;
        itemCount++;
        Debug.Log(item.GetName() + " added to inventory.");
    }
    else
    {
        Debug.Log("Inventory is full!");
    }
}

    /// <summary>
    /// Finds an item by its name.
    /// </summary>
    public Item FindItem(string name)
    {
         for (int i = 0; i < itemCount; i++)
    {
        if (items[i].GetName() == name)
        {
            return items[i];
        }
    }

    return null;
}

    public void ListItems()
    {
       
    if (itemCount == 0)
    {
        Debug.Log("Your inventory is empty.");
        return;
    }

    for (int i = 0; i < itemCount; i++)
    {
        Debug.Log(items[i].Describe());
    }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
