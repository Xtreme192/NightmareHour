using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HallwayFlickerHint : MonoBehaviour
{
    private Light _lightComponent;
    private Animator _animator;
    private AudioSource _audioSource;
    
    [SerializeField] private GameObject initialFlickeringLamp;
    private Light _initialFlickerLampLight;
    private Animator _initialFlickerLampAnimator;
    private AudioSource _initialFlickerLampAudioSource;
    [SerializeField] private KeyState[] secondFloorKeys;

    private Coroutine _keyStateCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _lightComponent = GetComponentInChildren<Light>();
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        
        _initialFlickerLampLight = initialFlickeringLamp.GetComponentInChildren<Light>();
        _initialFlickerLampAnimator = initialFlickeringLamp.GetComponent<Animator>();
        _initialFlickerLampAudioSource = initialFlickeringLamp.GetComponent<AudioSource>();
        
        _keyStateCoroutine = StartCoroutine(RunKeyChecker());
    }

    IEnumerator RunKeyChecker()
    {
        while (true)
        {
            if (CheckKeyStates())
            {
                StopCoroutine(_keyStateCoroutine);
                _keyStateCoroutine = null;
                _initialFlickerLampAnimator.StopPlayback();
                _initialFlickerLampAudioSource.enabled = false;
                _initialFlickerLampLight.enabled = false;
                _initialFlickerLampAnimator.enabled = false;
                
                //Enable this light.
                _lightComponent.enabled = true;
                _animator.enabled = true;
                _audioSource.enabled = true;
                
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private bool CheckKeyStates()
    {
        foreach(KeyState key in secondFloorKeys)
            if (key.keyFound == true)
                return true;

        return false;
    }
}
