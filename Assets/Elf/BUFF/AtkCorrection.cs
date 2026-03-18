using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AtkCorrection : Buff
{
    public AtkCorrection(Elf applier,Elf recipient, float durationTime,float value)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        this.value = value;
        isSetUp = false;
    }
    public override void Setup()
    {
        durationTimer = 0;

        if (value < 1)
            recipient.coeAtkBoost.Add(value);
        else
            recipient.addsAtkBoost.Add(value);
        durationTimer = 0;
        recipient.buffs.Add(this);
        if (value < 0)
            this.icon = GameManager.Instance.buffIcons["atkDown"];
        else
            this.icon = GameManager.Instance.buffIcons["atkUp"];
        if (recipient is Partner partner)
        {
            buffInstance = MonoBehaviour.Instantiate<RectTransform>(LevelManager.Instance.buffInstance, partner.panel.buffInfoParent);
            buffIcon = buffInstance.Find("BuffIcon").GetComponent<Image>();
            buffTime = buffInstance.Find("BuffTime").GetComponent<Text>();
            buffIcon.sprite = this.icon;
            partner.panel.AddBuffInPanel();
        }
        isSetUp = true;
    }
    public override void Affect()
    {
        if (isSetUp)
        {
            TimeUpdate();
        }
        else
        {
            Debug.Log("µ±«∞buffŒ¥‘ÿ»Î£°");
        }
    }
    public override void OnExpire()
    {
        base.OnExpire();
        recipient.addsAtkBoost.Remove(value);
    }
}
