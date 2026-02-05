using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static AudioSource audioSrc;
    public static AudioClip poatals;
    public static AudioClip click;
    public static AudioClip edit;
    public static AudioClip heaven;
    public static AudioClip hell;
    public static AudioClip move;
    public static AudioClip takeEffect;
    public static AudioClip throwDice;
    public static AudioClip win;
    public static AudioClip lose;

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
        poatals = Resources.Load<AudioClip>("Audio/poatals");
        click = Resources.Load<AudioClip>("Audio/click");
        edit = Resources.Load<AudioClip>("Audio/edit");
        heaven = Resources.Load<AudioClip>("Audio/heaven");
        hell = Resources.Load<AudioClip>("Audio/hell");
        move = Resources.Load<AudioClip>("Audio/move");
        takeEffect = Resources.Load<AudioClip>("Audio/takeEffect");
        throwDice = Resources.Load<AudioClip>("Audio/throw");
        win = Resources.Load<AudioClip>("Audio/win");
        lose = Resources.Load<AudioClip>("Audio/lose");
    }
    public static void PlayPoatals()
    {
        audioSrc.PlayOneShot(poatals);
    }
    public static void PlayClick()
    {
        audioSrc.PlayOneShot(click);
    }
    public static void PlayEdit()
    {
        audioSrc.PlayOneShot(edit);
    }
    public static void PlayHeaven()
    {
        audioSrc.PlayOneShot(heaven);
    }
    public static void PlayHell()
    {
        audioSrc.PlayOneShot(hell);
    }
    public static void PlayMove()
    {
        audioSrc.PlayOneShot(move);
    }
    public static void PlayTakeEffect()
    {
        audioSrc.PlayOneShot(takeEffect);
    }
    public static void PlayThrow()
    {
        audioSrc.PlayOneShot(throwDice);
    }
    public static void Playwin()
    {
        audioSrc.PlayOneShot(win);
    }
    public static void Playlose()
    {
        audioSrc.PlayOneShot(lose);
    }
}
