using UnityEngine;

public class ConsumeLight : MonoBehaviour
{
    [SerializeField] private LightType lightType;

    public LightType GetLightType()
    {
        return lightType;
    } 

    public enum LightType
    {
        RED,
        GREEN,
        BLUE,
        END
    }
}
