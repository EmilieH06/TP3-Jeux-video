
using UnityEngine;
//Voir script DynamicLightFog

public class LightVisualDistance : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private MeshRenderer visualRenderer;
    [SerializeField] private Light sourceLight;
    [SerializeField] private PlayerLight playerLight;

    private const float BASE_DISTANCE = 5f;
    private const float MIN_DISTANCE = 1f;

    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (player == null || visualRenderer == null || playerLight == null)
            return;

        float disappearDistance = Mathf.Lerp(
            MIN_DISTANCE,
            BASE_DISTANCE,
            Mathf.Clamp01(playerLight.GetLightPercentage() / 100f)
        );

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        visualRenderer.enabled = distance > disappearDistance;

        if (sourceLight != null)
        {
            visualRenderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetVector(
                "_GlowCenter",
                sourceLight.transform.position
            );

            visualRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
