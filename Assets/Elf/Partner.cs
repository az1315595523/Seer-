using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Partner : Elf
{
    public PartnerPanel panel;
    public float evolvePrice;
    public override void Start()
    {
        base.Start();
        animator.Play("idle");
        transform.tag = "Partner";
    }

    public void setPanel()
    {
        panel = Instantiate<PartnerPanel>(PlantManager.Instance.panel, PlantManager.Instance.parentOfPanel.transform);
        panel.Init(this);
    }
    public void OnMouseUpAsButton()
    {
        panel.gameObject.SetActive(!panel.gameObject.activeSelf);
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
        Destroy(panel);
    }
    IEnumerator enumerator(float duration)
    {
        Debug.Log(duration);
        yield return new WaitForSecondsRealtime(duration);
        skill.skillAnimator.gameObject.SetActive(false);
        LevelManager.Instance.skillMask.gameObject.SetActive(false);
        Time.timeScale = 1;
        skill.affect();
    }
    public void CastSkill()
    {
        if(this.skill.skillPrice<=LevelManager.Instance.diamonds)
        {
            Time.timeScale = 0;
            LevelManager.Instance.skillMask.gameObject.SetActive(true);
            skill.skillAnimator.gameObject.SetActive(true);
            state = State.Skill;
            float durationTime = skill.skillAnimator.GetCurrentAnimatorStateInfo(0).length;
            StartCoroutine(enumerator(durationTime));
            LevelManager.Instance.diamonds -= this.skill.skillPrice;
        }
    }
}
