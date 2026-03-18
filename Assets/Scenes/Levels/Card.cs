using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int No;
    public Button button;
    public int price;
    public Text priceShow;
    public Image image;
    public bool isCooling;

    public float coolTime;
    public float coolTimer=0;

    public Image mask;
    public bool isEnough;


    public Partner partner;

    // 定义事件
    public delegate void CardClicked(int cardNo);
    public static event CardClicked OnCardClicked;

    void Start()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        priceShow = GetComponentInChildren<Text>();
        mask = transform.Find("mask").GetComponent<Image>();
        mask.gameObject.SetActive(false);
        isCooling = false;
        isEnough = false;

        priceShow.text = price.ToString();
        button.onClick.AddListener(OnButtonClicked);
    }
    void OnButtonClicked()
    {
        if(OnCardClicked!=null)
        {
            OnCardClicked(No);
        }
    }
    private void Update()
    {
            if (Level.Instance.state != 0)
            {
                if (isCooling)
                {
                    mask.gameObject.SetActive(true);
                    if (coolTimer < coolTime)
                    {
                        coolTimer += Time.deltaTime;
                        mask.fillAmount = 1 - coolTimer / coolTime;
                    }
                    else
                    {
                        coolTimer = 0;
                        isCooling = false;
                    }
                }
                else
                {
                    if (mask.IsActive())
                        mask.gameObject.SetActive(false);
                }

                if(LevelManager.Instance.diamonds<price)
                {
                    image.color = Color.gray;
                    isEnough = false;
                }
                else
                {
                    image.color = Color.white;
                    isEnough = true;
                }
            }
    }
}
