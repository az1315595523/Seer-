using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    Partner partner;
    public delegate void MyDelegate();
    void Start()
    {
        partner = GetComponentInParent<Partner>();
    }
    void launchSkill()
    {
        partner.skill.affect();
    }
}
