using Cysharp.Threading.Tasks.Triggers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{

    private static GridManager _instance;
    public static GridManager Instance
    {
        get
        {
            return _instance;
        }
    }

    public Grid gridInstance;
    public GameObject parent;

    public Dictionary<Vector2, Grid> grids = new Dictionary<Vector2, Grid>(); 

    public Vector2 OSizeOfGrid = new Vector2(250, 125);
    public Vector2 OSizeOfGridsContainer = new Vector2(2320,1080);

    public float OleftGap = 10f;
    public float OtopGap = 400f;
    public float OrowGap = 100f;
    public float OcolGap = 100f;

    public float Othreshold;

    public List<float> rows;

    private void Start()
    {
        _instance = this;
        rows = new List<float>() { 0 };
    }
    public void setGrids(List<Vector2> pointOfGrids)
    {
        grids.Clear();
        float scale = GameManager.Instance.gameData.scale;
        Vector2 size = OSizeOfGrid * scale;
        float scaledHalfWidth = size.x / 2;
        float scaledHalfHeight = size.y / 2;

        float colGap = OcolGap * scale;
        float rowGap = OrowGap * scale;

        float deltaX = colGap + scaledHalfWidth;
        float deltaY = rowGap + scaledHalfHeight;

        float xSide = (OleftGap-OSizeOfGridsContainer.x/2) * scale;
        float ySide = (OSizeOfGridsContainer.y/2 - OtopGap) * scale;
        Debug.Log("xSide: " + xSide + "ySide :" + ySide);
        int maxRows = (int)GameManager.Instance.maxMapSize.x;
        int maxCols = (int)GameManager.Instance.maxMapSize.y+1;

        for (int row = 0; row < maxRows; row++)
        {
            for (int col = 0; col < maxCols; col++)
            {
                Vector2 point = new Vector2(row, col);
                Grid grid = Instantiate<Grid>(gridInstance, parent.transform);

                float xPos = xSide + deltaX * col + scaledHalfWidth * (col + 1);
                float yPos = ySide - deltaY * row - scaledHalfHeight * (row + 1);
                RectTransform rt = grid.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(xPos, yPos);
                rt.sizeDelta = size;
                grid.Point = point;

                if (pointOfGrids.Contains(point))
                {
                    if (!rows.Contains(row))
                        rows.Add(row);
                    grid.isVirtualGrid = false;
                }
                else
                {
                    grid.isVirtualGrid = true;
                    grid.gameObject.SetActive(false);
                }

                grids[point] = grid;
            }
        }
    }
    public (Grid, Vector2) getGridByMouse()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0; 
        float minDist = float.MaxValue;
        Grid closestGrid = null;
        Vector2 closestKey = Vector2.zero;

        foreach (var kvp in grids)
        {
            Grid grid = kvp.Value;
            Vector3 gridWorldPosition = grid.GetComponent<RectTransform>().TransformPoint(Vector3.zero);
            float dist = Vector2.Distance(new Vector2(mousePosition.x, mousePosition.y), new Vector2(gridWorldPosition.x, gridWorldPosition.y));

            if (dist < minDist)
            {
                minDist = dist;
                closestGrid = grid;
                closestKey = kvp.Key;
            }
        }
        Debug.Log("minDist: " + minDist);
        if (minDist < Othreshold * GameManager.Instance.gameData.scale)
        {
            return (closestGrid, closestKey);
        }
        else
        {
            return (null, Vector2.zero);
        }
    }
    public Grid getGridByPoint(Vector2 Point)
    {
        if (grids.TryGetValue(Point, out Grid grid))
        {
            return grid;
        }
        else
            return null;
    }
    public Grid GetGridByDist(Elf elf,int cur = -1)
    {
        Grid theGrid = elf.grid;
        Grid nextGrid = getGridByPoint(new Vector2((int)theGrid.Point.x, (int)theGrid.Point.y + cur));
        if (nextGrid != null)
        {
            float Dis1 = Mathf.Abs(theGrid.transform.position.x - elf.transform.position.x);
            float Dis2 = Mathf.Abs(nextGrid.transform.position.x - elf.transform.position.x);
            //Debug.Log("Dis1: " + Dis1 + "Dis2: " + Dis2);
            if (Dis1 > Dis2)
            {
                if (elf is Enemy enemy)
                {
                    nextGrid.enemies.Add(enemy);
                    theGrid.enemies.Remove(enemy);
                }
                Debug.Log("theNextGrid,x:" + nextGrid.Point.x + " y:" + nextGrid.Point.y);
                return nextGrid;
            }
            else
                return theGrid;
        }
        else
            return theGrid;
    }

}
