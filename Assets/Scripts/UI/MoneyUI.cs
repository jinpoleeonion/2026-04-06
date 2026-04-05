
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class MoneyUI : MonoBehaviour
{
    //Text myText;
    public TextMeshProUGUI myText;
    void Start()
    {
        //myText = GetComponent<Text>();
    }

   
    void Update()
    {
        if (GameManager.instance != null && myText != null)
        {
            myText.text = ": " + GameManager.instance.money.ToString();
        }
    }
}
