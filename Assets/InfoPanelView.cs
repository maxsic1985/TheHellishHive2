using UnityEngine;
using UnityEngine.UI;

public class InfoPanelView : MonoBehaviour
{
    public Text Name;
    public Text Description;
    public Text ItemType;
    public Image ItemImage;
    public Sprite EmptyImage;
    string newLine = string.Empty;


    
    void Update()
    {
        if (gameObject.activeSelf == false) return;
        if (InventoryManager.Instance.From != null)
        {
            ShowItemInfo();
        }
        else
        {
            ClearItemInfo();
        }
    }

    private void ClearItemInfo()
    {
        Name.text = "";
        Description.text = "";
        ItemType.text = "";
        ItemImage.sprite = EmptyImage;
    }

    private void ShowItemInfo()
    {
        var qualityTxt =
            string.Format(
                "<color=" + InventoryManager.Instance.From.CurrentItem.Item.GetQualityColor() + ">{0}</color>",
                InventoryManager.Instance.From.CurrentItem.Item.ItemName);
        
        
        Name.text = qualityTxt.ToString();
        
        string textDescr = string.Format(
            "{0}\n<color=green>{1} $</color>",
            InventoryManager.Instance.From.CurrentItem.Item.Description,
            (InventoryManager.Instance.From.CurrentItem.Item.Price / 2).ToString());

        Description.text = textDescr;
        ItemType.text = (InventoryManager.Instance.From.CurrentItem.Item.Price/2).ToString();
        ItemImage.sprite = InventoryManager.Instance.From.CurrentItem.spriteHighlith;
    }
}