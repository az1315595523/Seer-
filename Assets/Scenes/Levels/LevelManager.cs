using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{

    private static LevelManager _instance;
    public static LevelManager Instance
    {
        get
        {
            return _instance;
        }
    }


    public Image background;
    public Image cardsPanel;
    public Image choosePanel;
    public Image DiamondShown;
    public Button start;

    //原始尺寸

    public Vector2 OSizeOfBack = new Vector2(2720, 1080);
    public Vector2 OSizeOfchoosePanel = new Vector2(800, 900);
    public Vector2 OSizeOfcardsPanel = new Vector2(1000, 180);
    public Vector2 OSizeOfcard = new Vector2(120, 124);
    public Vector2 OSizeOfDiamondShown = new Vector2(100, 100);
    public Vector2 OSizeOfStartButton = new Vector2(300, 115);
    public Vector2 OSizeOfGrid = new Vector2(200, 100);
    public Vector2 OSizeOfSetting = new Vector2(90, 90);
    public Vector2 OXRangeOfEnemies = new Vector2(8, 9.5f);
    public float OGapBetweenBuffInfo = 20;

    public float CanvasScale = 0.01109f;
    //卡片选择栏
    public List<choiceCard> allChoiceCards;
    public List<choiceCard> unlockedCards;
    public float OrowGap;
    public float OcolumnGap;
    public float OtopGap;
    //卡片栏
    int count = 0;
    public List<Card> allCards;
    public List<Card> cards;
    public float OcardsGap;
    //卡片和序号的字典
    //map--映射 
    //键值对 (key -- value)  数组 int a[5];    a[2] = 5;   
    //Dinctionary<K,V> dict;  dict[key] = 
    public Dictionary<int, choiceCard> unlockedCardsDict = new Dictionary<int, choiceCard>();
    public Dictionary<int, Card> cardsDict = new Dictionary<int, Card>();
    //开始按钮
    public Vector2 OOffsetOfAnchor = new Vector2(750, -420);
    //技能遮罩
    public SpriteRenderer skillMask;

    public float moveDurationTime = 2.0f;
    public float diamonds;
    public float diamonsAddPC;
    float diamondsAddTimer;
    public float diamondsCycle;
    public Text diamonNum;
    public RectTransform panelsParent;

    public RectTransform buffInstance;

    void Start()
    {
        _instance = this;
        Level.Instance.state = 0;
        diamonNum.text = diamonds.ToString();
        gameResize(GameManager.Instance.gameData.scale);

        choiceCard.OnChoiceCardClicked += HandleChoiceCardClicked;
        Card.OnCardClicked += HandleCardClicked;
        start.onClick.AddListener(GameStart);
        start.gameObject.SetActive(false);
    }
    private void gameResize(float scale)
    {
        UIInit(scale);
        Level.Instance.GridsCreate();
        choosePanelInit(scale);
        cardsPanelInit(scale);
    }
    private async void GameStart()
    {
        start.gameObject.SetActive(false);
        choosePanel.gameObject.SetActive(false);
        cardsPanel.gameObject.SetActive(false);
        float offsetX = (OSizeOfBack.x - GameManager.Instance.Resolution.x) * GameManager.Instance.gameData.scale;
        BulletPool.Instance.InitPool();
        await MoveAsync(offsetX, moveDurationTime);
        cardsPanel.gameObject.SetActive(true);
        Level.Instance.state = 1;
        foreach(Card card in cards)
        {
            card.isCooling = true;
        }
    }
    //异步 代替协程 代替C#自带的异步
    private async UniTask MoveAsync(float offsetX,float durationTime)
    {
        float timer = 0;
        Vector3 startPosition = background.rectTransform.anchoredPosition;
        Vector3 targetPosition = startPosition + new Vector3(offsetX, 0, 0);
        Vector3 startPositionForEnemies = Level.Instance.enemiesParent.transform.position;
        Vector3 targetPositionForEnemies = startPositionForEnemies + new Vector3(offsetX * CanvasScale, 0, 0);
        while(timer<durationTime)
        {
            background.rectTransform.anchoredPosition = Vector3.Lerp(startPosition,targetPosition,timer/durationTime);
            Level.Instance.enemiesParent.transform.position = Vector3.Lerp(startPositionForEnemies, targetPositionForEnemies, timer / durationTime); 
            timer += Time.deltaTime;
            await UniTask.Yield();
        }
        background.rectTransform.anchoredPosition = targetPosition;
        panelsParent.anchoredPosition = targetPosition;
        Level.Instance.enemiesParent.transform.position = targetPositionForEnemies;

    }
    private void HandleChoiceCardClicked(int cardNo)
    {
        // 根据 cardNo 获取对应的 choiceCard 对象
        if (unlockedCardsDict.TryGetValue(cardNo, out choiceCard clickedCard))
        {
            if (count < Level.Instance.maxCards)
            {
                clickedCard.ischosen = true;
                clickedCard.image.sprite = clickedCard.choosenImage;

                Card card = cardsDict[cardNo];
                card.gameObject.SetActive(true);
                cards.Add(card);
                SortCardsChoosed(GameManager.Instance.gameData.scale);
                count++;
                UpdateStartButtonState();
            }
        }
    }
    private void HandleCardClicked(int cardNo)
    {
        if (Level.Instance.state == 0)
        {
            if (unlockedCardsDict.TryGetValue(cardNo, out choiceCard clickedCard))
            {
                clickedCard.ischosen = false;
                clickedCard.image.sprite = clickedCard.oriImage;

                Card card = cardsDict[cardNo];
                card.gameObject.SetActive(false);
                cards.Remove(card);
                SortCardsChoosed(GameManager.Instance.gameData.scale);
                count--;
                UpdateStartButtonState();
            }
        }
        else if(Level.Instance.state ==1)
        {
            Card card = cardsDict[cardNo];
            if((!card.isCooling)&& card.isEnough)
            {
                PlantManager.Instance.PrepareToPlant(card);
            }
        }
    }
    private void UpdateStartButtonState()
    {
        start.gameObject.SetActive(count == Level.Instance.maxCards);
    }

    private void choosePanelInit(float scale)
    {
        List<int> partnerIds = GameManager.Instance.gameData.partnerNo_s;
        allChoiceCards.Clear();
        choiceCard[] cards = choosePanel.GetComponentsInChildren<choiceCard>(true);
        allChoiceCards.AddRange(cards);

        unlockedCardsDict.Clear();

        foreach (choiceCard card in allChoiceCards)
        {
            RectTransform rectTrans = card.GetComponent<RectTransform>();
            rectTrans.sizeDelta = OSizeOfcard * scale;

            if (partnerIds.Contains(card.No))
            {
                card.gameObject.SetActive(true);
                unlockedCards.Add(card);
                unlockedCardsDict[card.No] = card; // 添加到字典中
            }
            else
            {
                card.gameObject.SetActive(false);
            }
        }
        SortUnlockedCards(scale);
    }
    private void cardsPanelInit(float scale)
    {
        allCards.Clear();
        Card[] cardsArr = cardsPanel.GetComponentsInChildren<Card>(true);
        allCards.AddRange(cardsArr);
        foreach(Card card in allCards)
        {
            RectTransform rt = card.GetComponent<RectTransform>();
            rt.sizeDelta *= scale;
            card.gameObject.SetActive(false);
            cardsDict[card.No] = card; // 添加到字典中
        }
        float cardsGap = OcardsGap * scale;
        float diamondWidth = OSizeOfDiamondShown.x * scale;
        DiamondShown.rectTransform.anchoredPosition = new Vector2((cardsGap + diamondWidth / 2)-(OSizeOfcardsPanel*scale).x/2,0);
        diamonNum.fontSize *= (int)scale;
    }
    private void SortUnlockedCards(float scale)
    {
        float scaledCardX = OSizeOfcard.x * scale / 2;
        float scaledCardY = OSizeOfcard.y * scale / 2;


        float xSide = -choosePanel.rectTransform.sizeDelta.x / 2;
        float ySide = choosePanel.rectTransform.sizeDelta.y / 2;
        float colGap = OcolumnGap * scale;
        float rowGap = OrowGap * scale;

        float deltaX = colGap + scaledCardX;
        float deltaY = rowGap + scaledCardY;

        float _ySide = ySide - OtopGap * scale;


        for (int i = 0; i < unlockedCards.Count; i++)
        {
            int row = i / 5;
            int col = i % 5;

            float xPos = xSide + deltaX * (col + 1) + scaledCardX * col;
            float yPos = _ySide - deltaY * (row + 1) - scaledCardY * row;

            RectTransform rectTrans = unlockedCards[i].GetComponent<RectTransform>();
            rectTrans.anchoredPosition = new Vector2(xPos, yPos);
        }
    }
    private void SortCardsChoosed(float scale)
    {
        float xSide = DiamondShown.rectTransform.anchoredPosition.x + DiamondShown.rectTransform.sizeDelta.x / 2;
        float gap = OcardsGap * scale;
        float halfCardsWidth = OSizeOfcard.x * scale / 2;
        float delta = gap + halfCardsWidth;
        int i = 0;
        foreach (Card card in cards)
        {
            float xPos = xSide + delta * (i+1) + halfCardsWidth*i;
            Debug.Log(xPos);
            RectTransform rt = card.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(xPos, 0);
            i++;
        }
    }
    //排序顺序
    //spriteRenderer 和 Canvas（下有Image）同档次。
    private void UIInit(float scale)
    {
        Vector2 newSizeOfBack = scale * OSizeOfBack;
        Vector2 newSizeOfcardsPanel = scale * OSizeOfcardsPanel;
        Vector2 newSizeOfchoosePanel = scale * OSizeOfchoosePanel;
        Vector2 newSizeOfstartButton = scale * OSizeOfStartButton;

        background.rectTransform.sizeDelta = newSizeOfBack;
        cardsPanel.rectTransform.sizeDelta = newSizeOfcardsPanel;
        choosePanel.rectTransform.sizeDelta = newSizeOfchoosePanel;
        start.GetComponent<RectTransform>().sizeDelta = newSizeOfstartButton;

        choosePanel.rectTransform.anchoredPosition = new Vector2(-GameManager.Instance.Resolution.x/2 + newSizeOfchoosePanel.x/2, -GameManager.Instance.Resolution.y / 2 + newSizeOfchoosePanel.y / 2);


        background.rectTransform.anchoredPosition = new Vector2(-(newSizeOfBack.x - GameManager.Instance.Resolution.x)/2,0);


        cardsPanel.rectTransform.anchoredPosition = new Vector2(-GameManager.Instance.Resolution.x / 2 + newSizeOfcardsPanel.x / 2, 
                                                                choosePanel.rectTransform.anchoredPosition.y + newSizeOfchoosePanel.y / 2 + newSizeOfcardsPanel.y / 2) ;

        start.GetComponent<RectTransform>().anchoredPosition = OOffsetOfAnchor * scale;

        if(skillMask==null)
        {
            GameObject gameObject = new GameObject("SkillMask");
            skillMask = gameObject.AddComponent<SpriteRenderer>();
            skillMask.sprite = GameManager.Instance.skillMask;
            skillMask.transform.parent = transform;
        }
        skillMask.transform.position = Vector2.zero;
        skillMask.sortingLayerName = "Skill";
        skillMask.gameObject.SetActive(false);
        skillMask.transform.localScale *= scale * 2;

    }

    public void Update()
    {
        if (Level.Instance.state == 1)
        {
            if (diamondsAddTimer < diamondsCycle)
            {
                diamondsAddTimer += Time.deltaTime;
            }
            else
            {
                diamonds += diamonsAddPC;
                diamondsAddTimer = 0;
            }
            diamonNum.text = diamonds.ToString();
        }
    }
}
