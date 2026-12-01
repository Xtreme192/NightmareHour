using System;
using UnityEngine;

namespace _Scripts
{
    public class ProximityEvent : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Flashlight") || other.name == "Flashlight")
                other.GetComponent<Flashlight>().ToggleFlashlight();
        }
    }
}
