using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class StaircaseScareController : MonoBehaviour
{
    [Header("Collectibles")]
    public XRGrabInteractable[] collectibles;

    [Header("Apparition")]
    public GameObject staircaseApparition;
    public float appearanceDuration = 2.5f;
    public float disappearanceDuration = 0.4f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip Sound;

    private bool scareTriggered = false;
    private Vector3 originalScale;

    private void Awake()
    {
        if (staircaseApparition != null)
        {
            originalScale = staircaseApparition.transform.localScale;
        }
    }

    private void OnEnable()
    {
        foreach (XRGrabInteractable collectible in collectibles)
        {
            if (collectible != null)
            {
                collectible.selectEntered.AddListener(OnCollectiblePickedUp);
            }
        }
    }

    private void OnDisable()
    {
        foreach (XRGrabInteractable collectible in collectibles)
        {
            if (collectible != null)
            {
                collectible.selectEntered.RemoveListener(OnCollectiblePickedUp);
            }
        }
    }

    private void OnCollectiblePickedUp(SelectEnterEventArgs args)
    {
        if (scareTriggered) return;

        scareTriggered = true;

        StartCoroutine(PlayStaircaseScare());
    }

    private IEnumerator PlayStaircaseScare()
    {
        Debug.Log("First collectible picked up. Staircase scare triggered.");

        if (audioSource != null && Sound != null)
        {
            audioSource.PlayOneShot(Sound);
        }

        
        if (staircaseApparition != null)
        {
            staircaseApparition.transform.localScale = originalScale;
            staircaseApparition.SetActive(true);
        }

        
        yield return new WaitForSeconds(appearanceDuration);

        

            staircaseApparition.SetActive(false);
            staircaseApparition.transform.localScale = originalScale;
        

        Debug.Log("Staircase apparition disappeared.");
    }
}
