using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ImageHover : MonoBehaviour
{
    public Image image;
    private void Start()
    {
        image.gameObject.SetActive(false);
    }

    private void OnMouseEnter()
    {
        image.gameObject.SetActive(true);
    }
    private void OnMouseExit()
    {
        image.gameObject.SetActive(false);
    }
}
