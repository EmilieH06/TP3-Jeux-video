using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    private static GameManager instance = null;
    public static GameManager Instance { get { return instance; } }
    private const int FIRST_GAMING_LEVEL = 0;
    private int actualLevel = 0;
    bool scenesAreInTransition = false;
    private InputAction pauseAction;
    private bool isPaused = false;
    private bool isAtExit = false;

    void Awake()
    {
        if (instance == null)
            instance = this;

        else if (instance != this)
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        actualLevel = SceneManager.GetActiveScene().buildIndex;
        pauseAction = InputSystem.actions.FindAction("Pause");
    }
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        ManagePauseGame();
    }
    public bool IsGamePaused()
    {
        return isPaused;
    }
    public void GotToExit()
    {
        Time.timeScale = 0f;
        isAtExit = true;
    }
    public bool IsAtExit()
    {
        return isAtExit;
    }

    private void ManagePauseGame()
    {
        if (pauseAction.WasPerformedThisFrame())
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
    }

    public void RestartLevel(float delay)
    {
        if (scenesAreInTransition) return; 

        scenesAreInTransition = true;

        StartCoroutine(RestartLevelDelay(delay, actualLevel));
    }
    private IEnumerator RestartLevelDelay(float delay, int level)
    {
        yield return new WaitForSeconds(delay);

        if (level == FIRST_GAMING_LEVEL)
            SceneManager.LoadScene("LuminaMaze");

        scenesAreInTransition = false;
    }

    public void ResetGame()
    {
        actualLevel = 0;
        isAtExit = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("LuminaMaze");
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
