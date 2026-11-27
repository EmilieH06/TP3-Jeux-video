using TMPro;
using UnityEngine;

public class Hud : MonoBehaviour
{
    [SerializeField] private TMP_Text lightPercentageText;
    [SerializeField] private PlayerLight playerLight;
    void Start()
    {
        
    }

    void Update()
    {
        lightPercentageText.text = Mathf.Round(playerLight.GetLightPercentage()).ToString() + "%";
    }
}
