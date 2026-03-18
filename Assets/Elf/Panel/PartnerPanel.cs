using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class PartnerPanel : MonoBehaviour
{
    public Image back;
    public Image head;
    public Image attribute;
    public Text partnerName;

    public Text skillName;
    public Text skillPrice;
    public Text evolvePrice;
    public Text deletePrice;

    public Partner partner;
    public Button evolveButton;
    public Button skillButton;
    public Button deleteButton;

    public Image health;
    public Text healthPercent;

    public Text atk;
    public Text speed;
    public Text maxHealth;

    int maxPerRow = 5;

    public RectTransform buffInfoParent;

    public void Init(Partner partner)
    {
        this.partner = partner;
        Sprite head = partner.head;
        Attribute attribute = partner.attribute;
        string partnerName = partner.elfName;
        string skillName;
        float skillPrice;
        if (partner.skill != null)
        {
            skillName = partner.skill.skillName;
            skillPrice = partner.skill.skillPrice;
            skillButton.onClick.AddListener(partner.CastSkill);
        }
        else
        {
            skillName = "";
            skillPrice = 0;
        }
        float deletePrice = 0;

        if (partner is IEvolution e)
        {
            float evolvePrice = partner.evolvePrice;
            this.evolvePrice.text = evolvePrice.ToString("f2");
            evolveButton.onClick.AddListener(e.Evolve);

        }
        else
        {
            evolveButton.enabled = false;
            this.evolvePrice.text = "0";
        }
        this.head.sprite = head;

        switch (attribute)
        {
            case Attribute.FIRE:
                this.attribute.sprite = GameManager.Instance.attributes["FIRE"];
                this.skillName.color = new Color(1, 0, 0);
                break;
            case Attribute.GRASS:
                this.attribute.sprite = GameManager.Instance.attributes["GRASS"];
                this.skillName.color = new Color(0, 1, 0);
                break;
            case Attribute.NATURE:
                this.attribute.sprite = GameManager.Instance.attributes["NATURE"];
                this.skillName.color = new Color(0.85f, 1, 0.65f);
                break;
            case Attribute.ORDINARY:
                this.attribute.sprite = GameManager.Instance.attributes["ORDINARY"];
                this.skillName.color = new Color(1, 0.8f, 0.3f);
                break;
            case Attribute.WATER:
                this.attribute.sprite = GameManager.Instance.attributes["WATER"];
                this.skillName.color = new Color(0.2f, 1, 1);
                break;
        }
        this.partnerName.text = partnerName;
        this.skillName.text = skillName;
        this.skillPrice.text = skillPrice.ToString();
        this.deletePrice.text = deletePrice.ToString();


        RectTransform rectTransform = GetComponent<RectTransform>();
        RectTransform gridRectTransform = partner.grid.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = gridRectTransform.anchoredPosition;
        rectTransform.anchoredPosition += new Vector2((back.rectTransform.sizeDelta.x + partner.spriteRenderer.bounds.size.x / LevelManager.Instance.CanvasScale) / 2,
            back.rectTransform.sizeDelta.y / 2);
        gameObject.SetActive(false);
    }
    void Update()
    {
        health.fillAmount = partner.hp / partner.maxHp;
        healthPercent.text = string.Format("{0:F1}/{1:F1}", partner.hp, partner.maxHp);
        atk.text = partner.atk.ToString();

        for (int i = 0; i < partner.buffs.Count; i++)
        {
            Buff buff = partner.buffs[i];
            buff.buffTime.text = ((int)(buff.durationTime - buff.durationTimer)).ToString();
        }

        speed.text = partner.atkSpeed.ToString();
        maxHealth.text = partner.maxHp.ToString();
    }
    public void AddBuffInPanel()
    {
        Buff buff = partner.buffs[partner.buffs.Count - 1];
        int count = partner.buffs.Count - 1;
        ResortBuffInPanel(buff,count);
    }
    public void RemoveBuffInPanel(int indexToRemove)
    {
        // 更新剩余 Buff 的位置
        for (int i = indexToRemove; i < partner.buffs.Count; i++)
        {
            Buff currentBuff = partner.buffs[i];
            ResortBuffInPanel(currentBuff,i);
        }
    }
    void ResortBuffInPanel(Buff buff,int count)
    {
        buff.buffInstance.sizeDelta *= GameManager.Instance.gameData.scale;
        buff.buffTime.fontSize *= (int)GameManager.Instance.gameData.scale;

        int row = count / maxPerRow;
        int column = count % maxPerRow;

        float halfWidthOfBuff = buff.buffIcon.rectTransform.sizeDelta.x / 2;
        float halfHeightOfBuff = buff.buffIcon.rectTransform.sizeDelta.y * 2 / 3;

        float gapBetweenBuffInfo = LevelManager.Instance.OGapBetweenBuffInfo * GameManager.Instance.gameData.scale;
        Vector3 leftTop = new Vector3(halfWidthOfBuff - buffInfoParent.sizeDelta.x / 2, halfHeightOfBuff);
        buff.buffInstance.anchoredPosition = new Vector3(leftTop.x + column * halfWidthOfBuff * 2 + column * gapBetweenBuffInfo, leftTop.y - row * halfHeightOfBuff * 2);

        if (row > 1)
        {
            buff.buffIcon.gameObject.SetActive(false);
            buff.buffTime.gameObject.SetActive(false);
        }
        else
        {
            buff.buffIcon.gameObject.SetActive(true);
            buff.buffTime.gameObject.SetActive(true);
        }
    }
}
