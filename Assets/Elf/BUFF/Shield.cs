using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Shield : Buff
{
    public Shield(Elf applier, Elf recipient, float value, float durationTime = -1)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        this.value = value;
        isSetUp = false;
    }
    public override void Setup()
    {
        recipient.addsAtkBoost.Add(value);
        for (int i = 0; i < recipient.buffs.Count; i++)
        {
            if (recipient.buffs[i] is Shield)
            {
                recipient.buffs.Remove(recipient.buffs[i]);
                break;
            }
        }
        base.Setup();
    }
    public override void Affect()
    {
        if(isSetUp)
        {
            TimeUpdate();
        }
    }
}
