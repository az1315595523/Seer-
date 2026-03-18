using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shuizhibodong : Skill
{
    public Shuizhibodong(Elf elf) : base(elf)
    {
        skillName = "Ë®Ö®²¨¶¯";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        Elf targetElf;
        Grid grid = elf.grid;
        Grid targetGrid = GridManager.Instance.getGridByPoint(new Vector2(grid.Point.x, grid.Point.y + 1));
        if(targetGrid!=null)
        {
            if(targetGrid.partner!=null)
            {
                targetElf = targetGrid.partner;
                SpeedCorrection speedCorrection = new SpeedCorrection(elf, targetElf, 20, 0.2f);
                speedCorrection.Setup();
            }
        }
    }
}
