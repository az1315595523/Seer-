using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    //单例模式
    //面向对象   静态类、静态方法。  static全局 。
    //在保证当前/全局仅有一个对象的时候采用  elf类有很多对象不适用  但level一次只有一关
    //--
    //Level.Instance.method()
    private static Level _instance;
    public static Level Instance
    {
        get
        {
            return _instance;
        }
    }
    //--
    public int state = 0;
    public int maxCards;
    public List<Vector2> pointOfGrids; // (row,col); row-(0,4)  col-(0,7)

    public List<Enemy> enemies;
    public List<int> numsPerRound;
    int maxRound;
    public int nowRound;
    public List<List<Enemy>> enemiesPerRound;

    public List<Enemy> nowEnemies;
    public GameObject enemiesParent;
    private void Start()
    {
        _instance = this;
        maxRound = numsPerRound.Count;
        nowRound = 0;
        enemiesPerRound = new List<List<Enemy>>();
        // 当前敌人的索引
        int enemyIndex = 0;
        // 遍历每一回合
        foreach (int num in numsPerRound)
        {
            // 创建一个新的 List<Enemy> 来存储这一回合的敌人
            List<Enemy> roundEnemies = new List<Enemy>(num);

            // 将指定数量的敌人添加到这一回合
            for (int i = 0; i < num; i++)
            {
                if (enemyIndex < enemies.Count)
                {
                    roundEnemies.Add(enemies[enemyIndex]);
                    enemyIndex++;
                }
                else
                {
                    Debug.LogWarning("敌人数量不足，无法填充所有回合。");
                    break;
                }
            }

            // 将这一回合的敌人列表添加到 enemiesPerRound
            enemiesPerRound.Add(roundEnemies);
        }

        nowEnemies = null;
    }
    public void GridsCreate()
    {
        GridManager.Instance.setGrids(pointOfGrids);
    }
    public void LevelRun()
    {
        if (nowEnemies == null)
        {
            nowEnemies = enemiesPerRound[nowRound];
            foreach (Enemy enemy in nowEnemies)
            {
                EnemyCreateRandom(enemy);
            }
        }
        if (state == 1)
        {
            if (nowEnemies.Count == 0)
            {
                nowEnemies = null;
                //在此可以处理一些等待的事件……
                nowRound++;
            }
            if (nowRound == maxRound)
            {
                Debug.Log("GameOver!");
            }
        }
    }
    public void EnemyCreateRandom(Enemy enemy)
    {
        enemy = Instantiate<Enemy>(enemy, enemiesParent.transform);
        enemy.state = Enemy.State.Idle;
        int index = Random.Range(0, GridManager.Instance.rows.Count);
        int row = (int)GridManager.Instance.rows[index];
        Grid grid = GridManager.Instance.getGridByPoint(new Vector2(row, GameManager.Instance.maxMapSize.y));
        float xPos = Random.Range(LevelManager.Instance.OXRangeOfEnemies.x, LevelManager.Instance.OXRangeOfEnemies.y)*GameManager.Instance.gameData.scale;
        SpriteRenderer spriteRenderer = enemy.GetComponent<SpriteRenderer>();
        float halfHeight = spriteRenderer.size.y / 2;
        Debug.Log("halfHeight: " + halfHeight);
        float yPos = grid.transform.position.y + halfHeight/2;
        enemy.transform.position = new Vector2(xPos, yPos);
        enemy.grid = grid;

    }
}
