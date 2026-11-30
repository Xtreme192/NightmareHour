using UnityEngine;

public class DrainPuzzleManager : MonoBehaviour
{
    public bool debrisCleared = false;
    public bool drainStarted = false;

    public GameObject debrisObject;

    public DrainWater drainWater;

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
    public void ClearDebris() {
        if (debrisCleared) return;

        debrisCleared = true;

        debrisObject.SetActive(false);
    }

    public void ActivateDrain() {
        if (!drainStarted) return;
        if (!debrisCleared) return;
        drainWater.StartDraining();
        drainStarted = true;
        //Checks debris completion and activates existing drainage logic.
    }


}
