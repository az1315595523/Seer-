using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LeftPlank : MonoBehaviour
{
    // Start is called before the first frame update
    public Button barButton;
    public GameObject leftPlank;
    bool isHidden;

    public Button kalanButton;
    public Button panuoButton;

    public GameObject Panuo;
    public GameObject Kalan;

    public Image PanuoText;
    public Image KalanText;

    Vector3 moveOffset = new Vector3(250, 0, 0);

    private void Start()
    {
        isHidden = true;
        barButton.onClick.AddListener(PlankClicked);
        Debug.Log(leftPlank.transform.localPosition);
        leftPlank.transform.localPosition = new Vector3(-835, 0, 0);
        leftPlank.transform.localPosition = leftPlank.transform.localPosition - moveOffset;
        panuoButton.onClick.AddListener(PanuoClicked);
        kalanButton.onClick.AddListener(KalanClicked);
    }

    void PlankClicked()
    {
        if(isHidden)
        {
            isHidden = false;
            leftPlank.transform.localPosition = leftPlank.transform.localPosition + moveOffset;
            barButton.transform.localScale = -barButton.transform.localScale;
        }
        else
        {
            isHidden = true;
            leftPlank.transform.localPosition = leftPlank.transform.localPosition - moveOffset;
            barButton.transform.localScale = -barButton.transform.localScale;
        }
    }

    void PanuoClicked()
    {
        Panuo.SetActive(true);
        PanuoText.gameObject.SetActive(true);
        KalanText.gameObject.SetActive(false);
        Kalan.SetActive(false);
    }
    void KalanClicked()
    {
        Panuo.SetActive(false);
        PanuoText.gameObject.SetActive(false);
        KalanText.gameObject.SetActive(true);
        Kalan.SetActive(true);
    }

}
