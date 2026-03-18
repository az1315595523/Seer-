using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    // Start is called before the first frame update

    public Button[] buttons;
    public string[] SceneName;
    public loadingManager loading;

    void Start()
    {
        loading = Instantiate<loadingManager>(loading,transform);
        for(int i=0;i<buttons.Length;i++)
        {
            Button b = buttons[i];
            string sn = SceneName[i];


            b.onClick.AddListener(() => loading.LoadNextScene(sn));
        }
    }
}
