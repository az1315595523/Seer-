using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Sprite Normal;
    public Sprite click;
    public Sprite hang;

    public Image buttonImage;
    public Image lightCircle;

    public AudioSource Login;

    int state;//

    private void Start()
    {
        buttonImage = GetComponent<Image>();
        buttonImage.sprite = Normal;
        state = 0;
        lightCircle.gameObject.SetActive(false);
    }
    void Update()
    {
        if(state!=0)
        {
            lightCircle.gameObject.SetActive(true);
            lightCircle.transform.Rotate(Vector3.forward*0.8f);
        }
        else
        {
            lightCircle.gameObject.SetActive(false);
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("鼠标进入");
        if (state == 0)
        {
            state = 1;
            buttonImage.sprite = hang;
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("鼠标离开");
        if (state == 1)
        {
            buttonImage.sprite = Normal; 
        }
        else if(state==2)
        {
            Debug.Log("按下时离开");
        }
        state = 0;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log("鼠标按下");
            if (state == 1)
            {
                buttonImage.sprite = click;
                state = 2;
            }
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if(state==2)
            {
                buttonImage.sprite = hang;
                Login.Play();
                state = 1;
            }
            else if(state==0)
            {
                buttonImage.sprite = Normal; 
                Debug.Log("离开后释放");
                state = 0;
            }
        }
    }
}
