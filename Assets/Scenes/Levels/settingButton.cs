using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class settingButton : MonoBehaviour
{
    public Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(settingStart);
    }


    void settingStart()
    {
        GameManager.Instance.gameData.scale += 0.2f;
    }
}
