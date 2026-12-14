using UnityEngine;

public class Inventory : MonoBehaviour
{
   private List<Item> items = new List<Item>();

    /// <summary>
    /// Adds an item to the inventory.
    /// </summary>
    public void AddItem(Item item)
    {
        items.Add(item);
    }

    /// <summary>
    /// Finds an item by its name.
    /// </summary>
    public Item FindItem(string name)
    {
        foreach (Item item in items)
        {
            if (item.GetName() == name)
            {
                return item;
            }
        }

        return null;
    }


    public void ListItems()
    {
        if (items.Count == 0)
        {
            Debug.Log("Your inventory is empty.");
        }
        else
        {
            foreach (Item item in items)
            {
                Debug.Log(item.Describe());
            }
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
