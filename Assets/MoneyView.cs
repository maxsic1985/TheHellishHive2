using UnityEngine;
using UnityEngine.UI;

public class MoneyView : MonoBehaviour
{
    private Text goldText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        goldText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if(goldText!=null) goldText.text = PlayerHelper.Instance.GoldCur.ToString();
    }
}
