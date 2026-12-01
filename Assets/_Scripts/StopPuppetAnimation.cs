using System;
using UnityEngine;

public class StopPuppetAnimation : MonoBehaviour
{
    [SerializeField] private GameObject puppet;

    private Animator _puppetAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _puppetAnimator = puppet.GetComponent<Animator>();
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            _puppetAnimator.StopPlayback();
    }
}
