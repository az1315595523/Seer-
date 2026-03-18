using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parasitism : Buff
{
    public float effectTime;
    public float effectTimer;

    public Parasitism(Elf applier, Elf recipient, float durationTime, float effectTime, float value = -1)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        if (value == -1)
            this.value = recipient.maxHp * 0.15f;
        else
            this.value = value;
        this.effectTime = effectTime;
        isSetUp = false;
    }
    public override void Setup()
    {
        effectTimer = 0;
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
                AtkParameter atkParameter = new AtkParameter(applier, recipient, Attribute.ORDINARY, Attribute.ORDINARY, value);
                float damage = Elf.MakeDamage(atkParameter,false,false);
                HealParameter healParameter = new HealParameter(applier, applier, damage);
                Elf.MakeHealing(healParameter);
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
    }
}
