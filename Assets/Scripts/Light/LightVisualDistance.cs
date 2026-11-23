
using UnityEngine;

public class LightVisualDistance : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private MeshRenderer visualRenderer;
    [SerializeField] private Light sourceLight;

    private float disappearDistance = 5f;

    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (player == null || visualRenderer == null)
            return;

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
