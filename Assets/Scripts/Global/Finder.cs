using UnityEngine;

public static class Finder
{
    private static GameManager gameManager;
    public static GameManager GameManager
    {
        get
        {
            if (gameManager == null)
                gameManager = FindWithTag<GameManager>("GameManager");
            return gameManager;
        }
    }

    private static T FindWithTag<T>(string tag) where T : class
    {
        var gameObject = GameObject.FindWithTag(tag);
        if (gameObject == null) return null;
        return gameObject.GetComponent<T>();
    }
}
