using UnityEngine;

public class DrainPuzzleManager : MonoBehaviour
{
    public bool debrisCleared = false;
    public bool drainStarted = false;

    public GameObject debrisObject;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            ClearDebris();
        }
    }
    void ClearDebris() {
        if (debrisCleared) return;

        debrisCleared = true;

        debrisObject.SetActive(false);
    }

    void ActivateDrain() {
        //Checks debris completion and activates existing drainage logic.
    }


}
