using UnityEngine;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;
using System.Diagnostics;
using System;

public class CatAnimation : MonoBehaviour
{
    GameObject CatNow;
    public AudioSource FishingRod;
    public AudioSource EatFish;



    private Coroutine animationCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CatNow = transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {

        if (Game.restarting == true)
            HandleGameReset();


        if (Game.score == 2 && Game.stage == 1)
        {
            Game.stage = 2;
            SetCatNow(0);
        }
        else if (Game.score == 4 && Game.stage == 2)
        {
            Game.stage = 3;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(1);
        }
        else if (Game.score == 6 && Game.stage == 3)
        {
            Game.stage = 4;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(2);
        }
        else if (Game.score == 8 && Game.stage == 4)
        {
            Game.stage = 5;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(3);
        }
        else if (Game.score == 10 && Game.stage == 5)
        {
            Game.stage = 6;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(4);
        }
        else if (Game.score == 12 && Game.stage == 6)
        {
            Game.stage = 7;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(5);
        }
        else if (Game.score == 14 && Game.stage == 7)
        {
            Game.stage = 8;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(6);
        }
        else if (Game.score == 16 && Game.stage == 8)
        {
            Game.stage = 9;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(7);
        }
        else if (Game.score == 18 && Game.stage == 9)
        {
            Game.stage = 10;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(8);
        }
        else if (Game.score == 20 && Game.stage == 10)
        {
            Game.stage = 11;
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            SetCatNow(9);

        }
    }

    void SetCatNow(int index)
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        FishingRod.Play();
        CatNow = gameObject.transform.GetChild(index).gameObject;
        animationCoroutine = StartCoroutine(ActivateChildrenSequentially());
        EatFish.Play();
    }


    IEnumerator ActivateChildrenSequentially()
    {
        for (int i = 0; i < 4; i++)
        {
            // 激活当前子物体
            CatNow.transform.GetChild(i).gameObject.SetActive(false);
            CatNow.transform.GetChild(i+1).gameObject.SetActive(true);

            // 等待指定时间后再激活下一个
            yield return new WaitForSeconds(0.1f);
        }
        if (Game.stage == 11)
        {
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
            CatNow = gameObject.transform.GetChild(10).gameObject;

            for (int i = 0; i < 7; i++)
            {
                // 激活当前子物体
                CatNow.transform.GetChild(i).gameObject.SetActive(false);
                CatNow.transform.GetChild(i + 1).gameObject.SetActive(true);

                // 等待指定时间后再激活下一个
                yield return new WaitForSeconds(0.1f);
            }

        }
    }
    void HandleGameReset()
    {
        if(CatNow != transform.GetChild(10).gameObject)
        {
            CatNow.transform.GetChild(4).gameObject.SetActive(false);
        }
        CatNow = transform.GetChild(10).gameObject;
        CatNow.transform.GetChild(7).gameObject.SetActive(false);
        CatNow = transform.GetChild(0).gameObject;
        CatNow.transform.GetChild(0).gameObject.SetActive(true);
        Game.restarting = false;

    }
}
