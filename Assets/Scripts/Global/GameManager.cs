using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private InputAction quitAction;

    private void Start()
    {
        quitAction = InputSystem.actions.FindAction("Quit");
    }

    private void Update()
    {
        ManageQuitGame();
    }

    private void ManageQuitGame()
    {
        if (quitAction.WasPerformedThisFrame())
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
