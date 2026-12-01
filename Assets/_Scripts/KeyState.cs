using UnityEngine;

public class KeyState : MonoBehaviour
{
    public bool keyFound = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetKeyFound()
    {
        keyFound = true;
    }
}
