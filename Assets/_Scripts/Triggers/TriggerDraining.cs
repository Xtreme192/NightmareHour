using UnityEngine;

public class TriggerDraining : MonoBehaviour
{
    [Header("Puzzle Reference")]
    public DrainPuzzleManager PuzzleManager;

    private void OnTriggerEnter(Collider other)
    {
        // Only respond to the player.
        if (!other.CompareTag("Player") &&
            !other.transform.root.CompareTag("Player"))
        {
            return;
        }

        Debug.Log("Player entered the drainage trigger.");

        if (PuzzleManager == null)
        {
            Debug.LogError("Drain Puzzle Manager is not assigned!");
            return;
        }

        if (!PuzzleManager.debrisCleared)
        {
            Debug.Log("Clear debris first before activating drain.");
            return;
        }

        Debug.Log("Trigger entered, activating drain.");

        PuzzleManager.ActivateDrain();
    }
}

