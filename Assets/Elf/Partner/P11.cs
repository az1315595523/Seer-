using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P11 : Partner
{

    bool setOK;

    public override void Start()
    {
        base.Start();
        setOK = false;
    }
    public override void Update()
    {
        base.Update();
        if(Level.Instance.state==1)
        {
            if(state!=State.UnReady)
            {
                if(!setOK)
                {
                    SetFireGrid();
                    setOK = true;
                }
            }
        }
    }
    void SetFireGrid()
    {
        int r = (int)grid.Point.x;
        int c = (int)grid.Point.y;
        Grid theTargerGrid = GridManager.Instance.getGridByPoint(new Vector2(r,c+2));
        if(theTargerGrid!=null)
        {
            FireGrid fireGrid = theTargerGrid.gameObject.AddComponent<FireGrid>();
            fireGrid.SetUp(0.1f);
        }
    }
}
