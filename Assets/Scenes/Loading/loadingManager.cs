using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;

public class loadingManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Image ship;
    public Image back;
    public Image background;
    public Text rate;

    public void Start()
    {
        background.gameObject.SetActive(false);
        back.gameObject.SetActive(false);
        ship.gameObject.SetActive(false);
        rate.gameObject.SetActive(false);
    }

    public void LoadNextScene(string SceneName)
    {
        background.gameObject.SetActive(true);
        back.gameObject.SetActive(true);
        ship.gameObject.SetActive(true);
        rate.gameObject.SetActive(true);

        Loading(SceneName).Forget();
    }
    async UniTaskVoid Loading(string SceneName)
    {
        var operation = SceneManager.LoadSceneAsync(SceneName);
        while (!operation.isDone)
        {
            ship.fillAmount = operation.progress;
            rate.text = "Мгдижа..." + (operation.progress) * 100 + "%";
            await UniTask.Yield();
        }
    }    
}
