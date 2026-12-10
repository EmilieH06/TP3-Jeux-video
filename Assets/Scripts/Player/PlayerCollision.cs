using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool isTakingDamage = false;
    private bool isExiting = false;
    private bool isEntering = false;
    private const float MUSIC_FADE_TIME = 2f;
    private const float GAME_MUSIC_VOLUME = 1f;
    private const float EXIT_MUSIC_VOLUME = 0.5f;

    void Start()
    {
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Monster") && !isTakingDamage)
        {
            OnTakeDamage(collider.gameObject);
            SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.MonsterEat, collider.gameObject.transform.position, 1f);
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
        SoundManager.Instance.ChangeMusic(SoundManager.Instance.GameMusic, MUSIC_FADE_TIME, GAME_MUSIC_VOLUME);
    }
    private void OnExiting()
    {
        isExiting = true;
        SoundManager.Instance.ChangeMusic(SoundManager.Instance.ExitMusic, MUSIC_FADE_TIME, EXIT_MUSIC_VOLUME);
    }
    private void OnTakeDamage(GameObject gameObj)
    {
        isTakingDamage = true;
        //Player take damage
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
