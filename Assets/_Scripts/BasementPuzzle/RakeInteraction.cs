
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RakeInteraction : MonoBehaviour
{
    [Header("References")]
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable rakeGrab;
    public DrainPuzzleManager puzzleManager;

    [Header("Interaction")]
    public string debrisZoneTag = "DebrisZone";

    private bool isInDebrisZone;
    private bool debrisAlreadyCleared;

    private void OnEnable()
    {
        if (rakeGrab != null)
        {
          //  rakeGrab.activated.AddListener(OnRakeActivated);
        }
    }

    private void OnDisable()
    {
        if (rakeGrab != null)
        {
           // rakeGrab.activated.RemoveListener(OnRakeActivated);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(debrisZoneTag))
        {
            isInDebrisZone = true;
            puzzleManager.ClearDebris();

            Debug.Log("Rake entered debris zone.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(debrisZoneTag))
        {
            isInDebrisZone = false;

            Debug.Log("Rake left debris zone.");
        }
    }

  /*  private void OnRakeActivated(
        ActivateEventArgs args)
    {
        if (debrisAlreadyCleared) return;

        if (!rakeGrab.isSelected) return;

        if (!isInDebrisZone)
        {
            Debug.Log("Move the rake toward the debris.");
            return;
        }

        if (puzzleManager == null)
        {
            Debug.LogError("Puzzle Manager is missing!");
            return;
        }

        debrisAlreadyCleared = true;

      


        Debug.Log("Rake successfully cleared debris!");
    }*/
}
