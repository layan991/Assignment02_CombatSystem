using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // STUBS: Partner A replaces these with the real UI logic in Phase 2.
    public void PlayerWon()  { Debug.Log("PLAYER WON (stub)"); }
    public void PlayerLost() { Debug.Log("PLAYER LOST (stub)"); }
}
