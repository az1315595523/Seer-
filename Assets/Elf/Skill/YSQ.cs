using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YSQ : Skill
{
    public YSQ(Elf elf) : base(elf)
    {
        skillName = "“ÙÀŸ»≠";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        Grid grid = elf.grid;
        int row = (int)grid.Point.x;
        for (int c = 0; c < GameManager.Instance.maxMapSize.y; c++)
        {
            Grid grid1 = GridManager.Instance.getGridByPoint(new Vector2(row, c));
            if (grid1.enemies != null)
            {
                List<Enemy> enemies = grid.enemies;
                for (int i = 0; i < enemies.Count; i++)
                {
                    AtkParameter atkParameter = new AtkParameter(elf, enemies[i], elf.attribute, enemies[i].attribute, elf.atk * 3);
                    Elf.MakeDamage(atkParameter);
                }
            }
        }
    }
}
