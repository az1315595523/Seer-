using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireGrid : MonoBehaviour
{
    public float damageBoost;
    int state;
    SpriteRenderer spriteRenderer;
    public void SetUp(float damageBoost)
    {
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = GameManager.Instance.flameGrid;
        spriteRenderer.sortingLayerName = "Bullet";
        transform.localScale /= LevelManager.Instance.CanvasScale;
        state = 1;
        this.damageBoost = damageBoost;
    }
    private void Update()
    {
        
    }
}
