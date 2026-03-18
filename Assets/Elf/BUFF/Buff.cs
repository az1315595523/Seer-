using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class Buff
{
    public Elf applier;
    public Elf recipient;
    public float durationTime;
    public float durationTimer;
    public float value;
    public Sprite icon;
    protected bool isSetUp;

    public RectTransform buffInstance;
    public Image buffIcon;
    public Text buffTime;
    public abstract void Affect();
    public virtual void Setup()
    {
        if (recipient.state != Elf.State.UnReady)
        {
            durationTimer = 0;
            recipient.buffs.Add(this);
            this.icon = GameManager.Instance.buffIcons[GetType().Name.ToLower()];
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
    }
    public void TimeUpdate()
    {
        if(durationTimer<durationTime)
        {
            durationTimer += Time.deltaTime;
        }
        else
        {
            OnExpire();
        }
    }
    public virtual void OnExpire()
    {
        int indexToRemove = recipient.buffs.IndexOf(this);
        recipient.buffs.RemoveAt(indexToRemove);
        if (recipient is Partner partner)
        {
            partner.panel.RemoveBuffInPanel(indexToRemove);
        }
        // 销毁相关的游戏对象
        if (buffInstance != null)
        {
            MonoBehaviour.Destroy(buffInstance.gameObject);
        }
        isSetUp = false;
    }
}
