using UnityEngine;
using System.Collections;

public class RespawnConsumeLight : MonoBehaviour
{
    private bool isRespawning = false;

    public bool IsRespawning()
    {
        return isRespawning;
    }

    public void HasBeenConsumed(float respawnTimer)
    {
        if (!isRespawning)
        {
            StartCoroutine(RespawnLight(respawnTimer));
        }
    }

    private IEnumerator RespawnLight(float respawnTimer)
    {
        isRespawning = true;
        Light light = GetComponentInChildren<Light>(true);

        if (light == null)
        {
            isRespawning = false;
            yield break;
        }

        float originalIntensity = light.intensity;
        light.intensity = 0f;

        float timer = 0f;

        while (timer < respawnTimer)
        {
            timer += Time.deltaTime;

            float percentage = Mathf.Clamp01(timer / respawnTimer);

            light.intensity = Mathf.Lerp(
                0f,
                originalIntensity,
                percentage
            );

            yield return null;
        }

        light.intensity = originalIntensity;
        isRespawning = false;
    }
}