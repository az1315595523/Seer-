using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class choiceCard : MonoBehaviour
{   
    public int No;
    public bool ischosen;
    public Sprite oriImage;
    public Sprite choosenImage;
    public Button button;
    public Image image;

    // 定义事件
    public delegate void ChoiceCardClicked(int cardNo);
    public static event ChoiceCardClicked OnChoiceCardClicked;

    private void Start()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        oriImage = image.sprite;
        ischosen = false;
        button.onClick.AddListener(OnButtonClicked);
    }
    private void OnButtonClicked()
    {
        if (OnChoiceCardClicked != null)
        {
            if (!ischosen)
            {
                OnChoiceCardClicked(No); 
            }
        }
    }
}
