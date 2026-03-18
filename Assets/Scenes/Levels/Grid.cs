using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{

    public bool isVirtualGrid;
    public Vector2 Point //ÐÐÁÐ×ø±ê
    {

        get;
        set;
    }
    public Partner partner;

    public List<Enemy> enemies;
    private void Start()
    {
        partner = null;
        enemies = new List<Enemy>();
    }
}
