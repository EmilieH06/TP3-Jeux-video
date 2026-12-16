using System;
using UnityEngine;
using System.Collections;

public class EnteringConsumeLight : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;
    private float volume = 1f;
    private const float RESPAWN_TIMER = 10f;

    private void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.CompareTag("Lights"))
        {
            RespawnConsumeLight respawn = hit.GetComponent<RespawnConsumeLight>();

            if (respawn != null && respawn.IsRespawning())
            {
                return;
            }

            ConsumeLight consumeLight = hit.GetComponent<ConsumeLight>();
            playerLight.GiveLightEffect(consumeLight.GetLightType());

            SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.LightFade, hit.transform.position, volume);

            if (respawn != null)
            {
                respawn.HasBeenConsumed(RESPAWN_TIMER);
            }
        }

    }
}
