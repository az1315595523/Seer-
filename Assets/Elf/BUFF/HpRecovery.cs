using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HpRecovery : Buff
{
    public float effectTime;
    public float effectTimer;

    public HpRecovery(Elf applier, Elf recipient, float durationTime, float effectTime, float value)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        this.value = value;
        this.effectTime = effectTime;
        isSetUp = false;
    }
    public override void Setup()
    {
        this.effectTimer = 0;
        base.Setup();
    }
    public override void Affect()
    {
        if (isSetUp)
        {
            if (effectTimer < effectTime)
            {
                effectTimer += Time.deltaTime;
            }
            else
            {
                Debug.Log("value: " + value);
                HealParameter healParameter = new HealParameter(applier, recipient, value);
                Elf.MakeHealing(healParameter, false, false);
                effectTimer = 0;
            }
            TimeUpdate();
        }
    }
}
