using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burns : Buff
{
    public float effectTime;
    public float effectTimer;
    public float coeAtkReduction;

    public Burns(Elf applier, Elf recipient, float durationTime, float effectTime, float value = -1, float coeAtkReduction = -0.2f)
    { 
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        if (value == -1)
            this.value = recipient.maxHp * 0.1f;
        else
            this.value = value;
        this.coeAtkReduction = coeAtkReduction;
        this.effectTime = effectTime;
        isSetUp = false;
    }
    public override void Setup()
    {
        effectTimer = 0;
        recipient.coeAtkBoost.Add(coeAtkReduction);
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
                AtkParameter atkParameter = new AtkParameter(applier, recipient, Attribute.ORDINARY, Attribute.ORDINARY, value);
                Elf.MakeDamage(atkParameter, false, false);
                effectTimer = 0;
            }
            TimeUpdate();
        }
        else
        {
            Debug.Log("µ±Ç°buffÎ´ÔØÈë£¡");
        }
    }
    public override void OnExpire()
    {
        base.OnExpire();
        recipient.coeAtkBoost.Remove(coeAtkReduction);
    }
}
