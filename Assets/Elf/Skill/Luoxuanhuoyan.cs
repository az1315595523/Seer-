using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Luoxuanhuoyan : Skill
{
    public Luoxuanhuoyan(Elf elf) : base(elf)
    {
        skillName = "ÂÝÐý»ðÑ×";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        if(elf.TryGetComponent<P11>(out P11 p11))
        {
            FireGrid fireGrid;
        }
    }
}
