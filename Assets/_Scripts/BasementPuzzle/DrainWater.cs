using System.Collections;
using UnityEngine;

public class DrainWater : MonoBehaviour
{
    [SerializeField] float lowerDuration = 5f;
    [SerializeField] float shrinkDuration = 5f;
    [SerializeField] float targetY = -0.36f;
    public AudioSource drain;

    public bool isDrained { get; private set; }
    bool draining;

    
    public void StartDraining()
    {
        if (draining || isDrained) return;
        draining = true;
        StartCoroutine(DrainRoutine());
    }

    IEnumerator DrainRoutine()
    {
        yield return StartCoroutine(LowerRoutine());
        drain.Play();
       // yield return StartCoroutine(ShrinkRoutine());
        isDrained = true;
        draining = false;
    }

    IEnumerator LowerRoutine()
    {
        float startY = transform.localPosition.y;
        float elapsed = 0f;

        while (elapsed < lowerDuration)
        {
            elapsed += Time.deltaTime;

            Vector3 p = transform.localPosition;
            p.y = Mathf.Lerp(startY, targetY,
                Mathf.Clamp01(elapsed / lowerDuration));

            transform.localPosition = p;

            yield return null;
        }

        Vector3 end = transform.localPosition;
        end.y = targetY;
        transform.localPosition = end;
    }
    // use gloabal scale

    /* IEnumerator ShrinkRoutine()
     {
         Vector3 startScale = transform.localScale;
         Vector3 targetScale = Vector3.zero;

         float elapsed = 0f;

         while (elapsed < shrinkDuration)
         {
             elapsed += Time.deltaTime;

             float progress = Mathf.Clamp01(elapsed / shrinkDuration);

             transform.localScale = Vector3.Lerp(
                 startScale,
                 targetScale,
                 progress
             );

             yield return null;
         }

         transform.localScale = targetScale;
     }
    */
}
