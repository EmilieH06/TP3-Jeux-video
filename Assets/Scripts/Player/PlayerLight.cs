using System;
using UnityEngine;

public class PlayerLight : MonoBehaviour
{
    //https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting-reference/lighting-window
    [SerializeField] private Light playerLight;
    [SerializeField] private PlayerCollision playerCollision;
    [SerializeField, Range(100f, 0f)] private float lightPercentage;
    [SerializeField, Range(100f, 0f)] private float brightenRedLightPercentage = 25f;
    [SerializeField, Range(100f, 0f)] private float brightenBlueLightPercentage = 15f;
    [SerializeField, Range(100f, 0f)] private float brightenGreenLightPercentage = 20f;
    private const float MAX_LIGHT_PERCENTAGE = 100f;
    private const float MIN_LIGHT_PERCENTAGE = 0f;
    private const float BASE_RANGE = 5f;
    private const float MIN_RANGE = 1f;
    private float range;
    private const float BASE_INTENSITY = 2f;
    private const float MIN_INTENSITY = 0.1f;
    private float intensity;
    private float lightConsumeTimer = 0f;
    private float maxLightConsumeTimer = 0.15f;
    private int lastReachedThreshold = 100;
    private bool hasPlayedDeadSound = false;
    private GameManager gameManager;
    void Awake()
    {
        intensity = BASE_INTENSITY;
        range = BASE_RANGE;
    }
    void Start()
    {
        gameManager = GameManager.Instance;
    }

    void Update()
    {
        OnLightConsume();
        HasDied();
    }

    private void HasDied()
    {
        if (!IsLightAlive() && !hasPlayedDeadSound)
        {
            SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.PlayerKilled, gameObject.transform.position, 1f);
            hasPlayedDeadSound = true;
        }
    }

    private void OnLightConsume()
    {
        if (!playerCollision.IsEntering())
        {
            return;
        }
        lightConsumeTimer += Time.deltaTime;

        if (maxLightConsumeTimer < lightConsumeTimer)
        {
            lightPercentage -= 0.5f;
            //https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Mathf.Clamp01.html
            float percentage = Mathf.Clamp01(lightPercentage / 100f);

            //https://discussions.unity.com/t/increment-value-depending-on-other-value/197014/2
            range = Mathf.Lerp(MIN_RANGE, BASE_RANGE, percentage);
            intensity = Mathf.Lerp(MIN_INTENSITY, BASE_INTENSITY, percentage);

            playerLight.intensity = intensity;
            playerLight.range = range;

            lightConsumeTimer = 0f;

            int currentThreshold = (int)Math.Ceiling(lightPercentage / 10f) * 10;
            if (currentThreshold < lastReachedThreshold)
            {
                lastReachedThreshold = currentThreshold;

                maxLightConsumeTimer += 0.02f;
            }
        }
    }

    public void GiveLightEffect(ConsumeLight.LightType lightType)
    {
        switch (lightType)
        {
            case ConsumeLight.LightType.RED:
                OnLightBrightened(brightenRedLightPercentage);
                break;

            case ConsumeLight.LightType.GREEN:
                OnLightBrightened(brightenGreenLightPercentage);
                break;

            case ConsumeLight.LightType.BLUE:
                OnLightBrightened(brightenBlueLightPercentage);
                break;

            case ConsumeLight.LightType.END:
                gameManager.GotToExit();
                break;
        }
    }

    private void OnLightBrightened(float percentage)
    {
        lightPercentage += percentage;
        if (lightPercentage > MAX_LIGHT_PERCENTAGE)
        {
            lightPercentage = MAX_LIGHT_PERCENTAGE;
        }
    }
    public void OnLightReduce(float percentage)
    {
        lightPercentage -= percentage;
        if (lightPercentage < MIN_LIGHT_PERCENTAGE)
        {
            lightPercentage = MIN_LIGHT_PERCENTAGE;
        }
    }

    public float GetLightPercentage()
    {
        return lightPercentage;
    }

    public bool IsLightAlive()
    {
        if (lightPercentage <= 0) {
            lightPercentage = 0;
            return false;
        }
        return true;
    }
}
