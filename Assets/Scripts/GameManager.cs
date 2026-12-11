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

        DisablePlayerControl();   

        Debug.Log(message);
    }

    // Disabling a script stops its Update; PlayerCombat's OnDisable cancels a punch in progress.
    private void DisablePlayerControl()
    {
        GameObject player = GameObject.FindWithTag(Tags.Player);
        if (player == null)
        {
            Debug.LogWarning("GameManager: no object tagged Player found, cannot disable controls.");
            return;
        }

        MonoBehaviour[] playerScripts = player.GetComponents<MonoBehaviour>();
        for (int i = 0; i < playerScripts.Length; i++)
        {
            playerScripts[i].enabled = false;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}