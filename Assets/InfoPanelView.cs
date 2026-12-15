using UnityEngine;
using UnityEngine.UI;

public class InfoPanelView : MonoBehaviour
{
    public Text Name;
    public Text Description;
    public Text ItemType;
    public Text ItemQuality;
    public Image ItemImage;
    string newLine = string.Empty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InventoryManager.Instance.From != null)
        {
           var qualityTxt= string.Format("<color=" + InventoryManager.Instance.From.CurrentItem.Item.GetQualityColor() + ">{0}</color>",InventoryManager.Instance.From.CurrentItem.Item.ItemName);  
            Name.text = qualityTxt.ToString();
           // Name.text = InventoryManager.Instance.From.CurrentItem.Item.ItemName;
            Description.text = InventoryManager.Instance.From.CurrentItem.Item.Description;
          
            
            ItemQuality.text = qualityTxt;
            ItemType.text = InventoryManager.Instance.From.CurrentItem.Item.ItemType.ToString();
            ItemImage.sprite = InventoryManager.Instance.From.CurrentItem.spriteHighlith;
            //Debug.Log(InventoryManager.Instance.From.CurrentItem.GetToolTip());

        }
    }
}
