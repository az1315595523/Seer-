using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WS : Skill
{
    public WS(Elf elf) : base(elf)
    {
        skillName = "ÍæË®";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        AtkCorrection speedUp = new AtkCorrection(elf, elf, 30, 0.15f);
        speedUp.Setup();
    }
}
