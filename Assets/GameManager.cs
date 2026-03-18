using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameObject("GameManager").AddComponent<GameManager>();
                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }
    }
    private string saveFilePath;
    // 示例存档数据类
    [System.Serializable]
    public class GameData
    {
        //preference  
        public float scale;
        
        //partnerInfo
        public List<int> partnerNo_s;
        //LevelsInfo;
        public List<int> levelNo_s;
    }
    public GameData gameData;
    public Vector2 Resolution = new Vector2(1920,1080);
    public Vector2 maxMapSize = new Vector2(5,7);
    public Dictionary<string, Sprite> attributes;
    public Dictionary<string, Sprite> buffIcons;
    public Sprite flameGrid;
    public Sprite skillMask;
    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        saveFilePath = Path.Combine(Application.persistentDataPath, "savefile.json");
        loadGame();
    }
    public void saveGame()
    {
        string json = JsonUtility.ToJson(gameData);

        File.WriteAllText(saveFilePath, json);

        Debug.Log("Game Saved to: " + saveFilePath);
    }
    public void InitializeGameData()
    {
        gameData = new GameData
        {
            scale = 1.0f,
            partnerNo_s = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 },
            levelNo_s = new List<int>() { 1, 2, 3,4,5,6,7,8,9,10,11,12,13,14,15,16,17 }
        };
        saveGame();
    }
    public void loadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            //未找到存档，初始化游戏。
            InitializeGameData();
        }
        // 读取文件内容
        string json = File.ReadAllText(saveFilePath);
        // 反序列化JSON字符串为SaveData对象
        gameData = JsonUtility.FromJson<GameData>(json);
        LoadResources();

    }
    //有些资源不一定用得上 优化-不加载。
    private void LoadResources()
    {
        attributes = LoadSpritesFromResources("Attributes");
        buffIcons = LoadSpritesFromResources("BuffIcons");
        flameGrid = Resources.Load<Sprite>("flame");
        skillMask = Resources.Load<Sprite>("skillMask");
        Debug.Log("Attributes loaded: " + attributes.Count);
        Debug.Log("BuffIcons loaded: " + buffIcons.Count);
    }
    //Sprite--精灵 
    private Dictionary<string, Sprite> LoadSpritesFromResources(string resourcePath)
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>(resourcePath);
        Dictionary<string, Sprite> spriteDict = new Dictionary<string, Sprite>();

        foreach (Sprite sprite in sprites)
        {
            spriteDict[sprite.name] = sprite;
        }

        return spriteDict;
    }
}
