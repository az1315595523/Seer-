using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Duochongxuanwo : Skill
{
    public Duochongxuanwo(Elf elf) : base(elf)
    {
        skillName = "∂‡÷ÿ–˝Œ–";
        skillPrice = 50;
    }
    public override void affect()
    {
        //HealParameter healParameter = new HealParameter(elf, elf, elf.maxHp / 2);
        //float heal = Elf.MakeHealing(healParameter);
        //Vector2 vector2 = new Vector2(elf.grid.Point.x, elf.grid.Point.y + 1);
        //Grid gridBehind = GridManager.Instance.getGridByPoint(vector2);
        //if (gridBehind != null)
        //{
        //    if (gridBehind.partner != null)
        //    {
        //        HealParameter healParameter1 = new HealParameter(elf, gridBehind.partner, heal);
        //        Elf.MakeHealing(healParameter1);
        //    }
        //}
    }
}
