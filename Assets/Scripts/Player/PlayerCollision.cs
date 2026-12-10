using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool isTakingDamage = false;
    private bool isExiting = false;
    private bool isEntering = false;
    private const float MUSIC_FADE_TIME = 2f;

    void Start()
    {
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Monster") && !isTakingDamage)
        {
            OnTakeDamage();
        }
        else if (collider.gameObject.CompareTag("Entrance") && !isEntering)
        {
            OnEntering();
            collider.gameObject.SetActive(false);
        }
        else if (collider.gameObject.CompareTag("Exit") && !isExiting)
        {
            OnExiting();
            collider.gameObject.SetActive(false);
        }
    }
    private void OnEntering()
    {
        isEntering = true;
        //GameStart
        SoundManager.Instance.ChangeMusic(SoundManager.Instance.GameMusic, MUSIC_FADE_TIME);
    }
    private void OnExiting()
    {
        isExiting = true;
        SoundManager.Instance.ChangeMusic(SoundManager.Instance.ExitMusic, MUSIC_FADE_TIME);
    }
    private void OnTakeDamage()
    {
        isTakingDamage = true;
        //Player take damage
        //Bite sound
    }

    public bool IsTakingDamage()
    {
        return isTakingDamage;
    }
    public bool IsEntering()
    {
        return isExiting;
    }
    public bool IsExiting()
    {
        return isExiting;
    }
}
