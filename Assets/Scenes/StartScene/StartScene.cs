using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScene : MonoBehaviour
{
    // Start is called before the first frame update
    public SpriteRenderer tip1;
    public SpriteRenderer tip2;
    bool isLoading;
    float delayBetweentips = 0.5f;
    float delayTimer = 0;

    int state;
    float tip1Time = 2;
    float tip1Timer = 0;

    float tip2Time = 2;
    float tip2Timer = 0;

    void Start()
    {
        isLoading = false;
        tip1.color = new Vector4(tip1.color.r, tip1.color.g, tip1.color.b, 0);
        tip2.color = new Vector4(tip2.color.r, tip2.color.g, tip2.color.b, 0);
        state = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(!isLoading)
        {
            isLoading = true;
        }
        else
        {
            if(state==0)
            {
                state = 1;
            }
            else if(state ==1)
            {
                if(tip1Timer<tip1Time)
                {
                    tip1Timer += Time.deltaTime;
                    tip1.color = new Vector4(tip1.color.r, tip1.color.g, tip1.color.b, tip1Timer/tip1Time);
                }
                else
                {
                    tip1.color = new Vector4(tip1.color.r, tip1.color.g, tip1.color.b, 0);
                    state = 2;
                }
            }
            else if(state==2)
            {
                if(delayTimer<delayBetweentips)
                {
                    delayTimer += Time.deltaTime;
                }
                else
                {
                    delayTimer = 0;
                    state = 3;
                }
            }
            else if(state==3)
            {
                if (tip2Timer < tip2Time)
                {
                    tip2Timer += Time.deltaTime;
                    tip2.color = new Vector4(tip2.color.r, tip2.color.g, tip2.color.b, tip2Timer / tip2Time);
                }
                else
                {
                    tip2.color = new Vector4(tip2.color.r, tip2.color.g, tip2.color.b, 0);
                    state = 4;
                }
            }
            else if(state==4)
            {
                Debug.Log("×¼±¸Ìø×ª");
                SceneManager.LoadScene(1);
            }
        }
    }
}
