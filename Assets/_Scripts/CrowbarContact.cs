using UnityEngine;

public class CrowbarContact : MonoBehaviour
{
    public GameObject breakObjects;
    private AudioSource _breakSoundFX;
    public float delayTime = 5f;
    private bool isBroken = false;

    private void Start()
    {
        _breakSoundFX = GetComponent<AudioSource>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision with " + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Crowbar"))
        {
            if (isBroken == false)
            {
                if (!_breakSoundFX.isPlaying)
                    _breakSoundFX.Play();
                GameObject chunks = Instantiate(breakObjects, transform.position, transform.rotation);
                GetComponent<Renderer>().enabled = false;
                Destroy(gameObject, 2.0f);
                isBroken = true;
                Destroy(chunks, delayTime);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision with " + other.gameObject.tag);
        if (other.gameObject.CompareTag("Crowbar"))
        {
            if (isBroken == false)
            {
                if (!_breakSoundFX.isPlaying)
                    _breakSoundFX.Play();
                GameObject chunks = Instantiate(breakObjects, transform.position, transform.rotation);
                GetComponent<Renderer>().enabled = false;
                Destroy(gameObject, 2.0f);
                isBroken = true;
                Destroy(chunks, delayTime);
            }
        }
    }
}
