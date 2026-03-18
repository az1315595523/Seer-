using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class PlanetButton : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    // Start is called before the first frame update
    Button button;
    public GameObject levelPanel;

    bool isOpen;
    bool isMouseOver;

    float moveSpeed =5f;
    float moveRange = 0.2f;
    Vector3 startPosition;

    void Start()
    {
        button = GetComponent<Button>();
        levelPanel.gameObject.SetActive(false);
        isOpen = false;
        isMouseOver = false;
        startPosition = transform.position;
        button.onClick.AddListener(updatePanel);
    }
    void Update()
    {
        Debug.Log(moveRange);
        if (isMouseOver)
        {
            float newY = Mathf.Sin(Time.time * moveSpeed) * moveRange;
            transform.position = startPosition + new Vector3(0, newY, 0);
            Debug.Log("move :" + newY + "position: " + transform.position) ;
        }
        else
        {
            transform.position = startPosition;
        }
    }
    void updatePanel()
    {
        levelPanel.SetActive(!isOpen);
        isOpen = !isOpen;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseOver = false;
    }

}
