using System;
using UnityEngine;

public class EnteringConsumeLight : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;
    private void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.CompareTag("Lights"))
        {
            ConsumeLight consumeLight = hit.GetComponent<ConsumeLight>();
            playerLight.GiveLightEffect(consumeLight.GetLightType());

            SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.LightFade, hit.transform.position, 1f);
            hit.gameObject.SetActive(false);
        }
    }
}
