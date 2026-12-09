using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [SerializeField] private TMP_Text lightPercentageText;
    [SerializeField] private TMP_Text pause;
    [SerializeField] private TMP_Text dead;
    [SerializeField] private TMP_Text done;
    //https://discussions.unity.com/t/how-to-reference-tmpro-button/778999
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private PlayerLight playerLight;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameManager.Instance;
        quitButton.onClick.AddListener(ManageQuitGame);
        restartButton.onClick.AddListener(ManageQuitGame);//Temp //ManageRestartGame
    }

    private void Update()
    {
        lightPercentageText.text = Mathf.Round(playerLight.GetLightPercentage()).ToString() + "%";
        ShowPauseScreen();
        //ShowDoneScreen();
        ShowDeadScreen();
    }

    private void ShowPauseScreen()
    {
        if (gameManager.IsGamePaused())
        {
            pause.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
        }
        else
        {
            pause.gameObject.SetActive(false);
            quitButton.gameObject.SetActive(false);
        }
    }

    private void ShowDeadScreen()
    {
        if (!playerLight.IsLightAlive())
        {
            dead.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
        }
        else
        {
            dead.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(false);
        }
    }

    private void ShowDoneScreen()
    {
        if (!playerLight.IsLightAlive())
        {
            done.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
        }
        else
        {
            done.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(false);
        }
    }

    private void ManageQuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
