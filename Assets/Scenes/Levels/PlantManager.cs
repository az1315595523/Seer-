using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantManager : MonoBehaviour
{

    private static PlantManager _instance;
    public static PlantManager Instance
    {
        get
        {
            return _instance;
        }
    }

    public bool beReady;
    public GameObject parent;
    public Partner preparedPartner;
    public Card preparedCard;
    GameObject tempImage;
    bool isLeftMouseButtonDown;
    bool isRightMouseButtonDown;
    public PartnerPanel panel;
    public GameObject parentOfPanel;

    private void Start()
    {
        _instance = this;
        isLeftMouseButtonDown = false;
        isRightMouseButtonDown = false;
    }
    public void PrepareToPlant(Card card)
    {
        if (!beReady)
        {
            if (card.partner != null)
            {
                preparedCard = card;
                preparedPartner = Instantiate<Partner>(card.partner, parent.transform);
                preparedPartner.state = Elf.State.UnReady;
                // 确保动画停在第一帧
                Animator animator = preparedPartner.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.Play(animator.GetCurrentAnimatorStateInfo(0).shortNameHash, 0, 0);
                    animator.speed = 0;
                }
                beReady = true;
            }
        }
    }
    void Update()
    {
        if(beReady)
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Camera.main.nearClipPlane; 
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            preparedPartner.transform.position = worldPosition;
            (Grid closestGrid, Vector2 gridPosition) = GridManager.Instance.getGridByMouse();
            if (closestGrid != null && closestGrid.partner==null && !closestGrid.isVirtualGrid)
            {
                CreateSpriteOnGrid(closestGrid);
                
                if(Input.GetMouseButtonDown(0))
                {
                    isLeftMouseButtonDown = true;
                }
                if(Input.GetMouseButtonUp(0))
                {
                    if(isLeftMouseButtonDown)
                    {
                        Debug.Log("左键释放");
                        isLeftMouseButtonDown = false;
                        if (Plant(closestGrid))
                        {
                            PlantCancel();
                            Destroy(tempImage);
                        }
                    }
                }
            }
            else
            {
                Destroy(tempImage);
            }
            if (Input.GetMouseButtonDown(1))
            {
                isRightMouseButtonDown = true;
            }
            if (Input.GetMouseButtonUp(1))
            {
                if (isRightMouseButtonDown)
                {
                    Debug.Log("右键释放");
                    isRightMouseButtonDown = false;
                    Destroy(preparedPartner.gameObject);
                    if (tempImage != null)
                        Destroy(tempImage);
                    PlantCancel();
                }
            }
        }
    }
    public bool Plant(Grid grid)
    {
        if (grid.partner == null)
        {
            if (LevelManager.Instance.diamonds >= preparedCard.price)
            {
                preparedPartner.transform.position = tempImage.transform.position;
            // 恢复动画器
                Animator animator = preparedPartner.GetComponent<Animator>();
                animator.speed = 1;
                grid.partner = preparedPartner;
                preparedPartner.grid = grid;
                preparedPartner.spriteRenderer.sortingOrder = (int)grid.Point.x;
                preparedPartner.setPanel();
                preparedPartner.state = Elf.State.Idle;
                LevelManager.Instance.diamonds -= preparedCard.price;
                preparedCard.isCooling = true;
                preparedCard.coolTimer = 0;
                return true;
            }
            else
                return false;
        }
        else
            return false;
    }
    private void PlantCancel()
    {
        beReady = false;
        preparedPartner = null;
        preparedCard = null;
    }
    private void CreateSpriteOnGrid(Grid grid)
    {
        if (tempImage == null)
        { 
            tempImage = new GameObject("image");
            SpriteRenderer sr = tempImage.AddComponent<SpriteRenderer>();
        }
        tempImage.transform.SetParent(grid.transform);
        SpriteRenderer spriteRenderer = tempImage.GetComponent<SpriteRenderer>();
        float halfHeight = spriteRenderer.bounds.size.y / 2;
        Debug.Log("halfHeight: " + halfHeight);
        tempImage.transform.position = grid.transform.position + new Vector3(0, halfHeight/2, 0);
        tempImage.transform.localScale = preparedPartner.transform.localScale / LevelManager.Instance.CanvasScale;
        tempImage.transform.rotation = preparedPartner.transform.rotation;

        spriteRenderer.sprite = preparedPartner.GetComponent<SpriteRenderer>().sprite;
        spriteRenderer.color = new Vector4(spriteRenderer.color.r,spriteRenderer.color.g,spriteRenderer.color.b,0.6f);
        spriteRenderer.sortingOrder = (int)grid.Point.x;
        spriteRenderer.sortingLayerName = "ELF";
    }
}
