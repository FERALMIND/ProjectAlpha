using UnityEngine;
using UnityEngine.UI;

public class ItemVisual : MonoBehaviour
{

    public ItemStats itemStats;
    public Text nameItem;
    public Text descriptionItem;

    public void SetVisual()
    {
        //itemStats = GetComponent<Item>().itemstats;
        nameItem.text = itemStats.name;
        descriptionItem.text = itemStats.description;
    }

}
