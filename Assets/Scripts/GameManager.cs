using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Text resultText;

    private bool gameEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (resultText == null)
        {
            Debug.LogError(
                "GameManager: Result Text is not assigned.");
            return;
        }

        resultText.gameObject.SetActive(false);
    }

    public void PlayerWon()
    {
        ShowResult("You Won");
    }

    public void PlayerLost()
    {
        ShowResult("You Lose");
    }

    private void ShowResult(string message)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (resultText != null)
        {
            resultText.text = message;
            resultText.gameObject.SetActive(true);
        }

        Debug.Log(message);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}