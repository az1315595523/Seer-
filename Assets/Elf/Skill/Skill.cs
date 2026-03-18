using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Skill
{
    public string skillName;
    public float skillPrice;
    public Elf elf;
    public Animator skillAnimator;
    public Skill(Elf elf) 
    {
        this.elf = elf;
        Animator[] animators = elf.GetComponentsInChildren<Animator>(true);
        foreach (Animator animator in animators)
        {
            if (animator.gameObject != elf.gameObject)
            {
                skillAnimator = animator;
                break;
            }
        }
        skillAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
        skillAnimator.GetComponent<SpriteRenderer>().sortingLayerName = "Skill";
        skillAnimator.GetComponent<SpriteRenderer>().sortingOrder = 1;
    }
    public abstract void affect();
}
