using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicAudioManager : MonoBehaviour
{
    [Header("Music Tracks")]
    public AudioSource stealthTrack;
    public AudioSource combatTrack;
    public AudioSource finisherTrack;

    [Header("Transition Settings")]
    public float fadeSpeed = 3f;

    [Header("Audio Ducking")]
    public float duckingMultiplier = 0.2f;
    public float duckingRecoverySpeed = 1.5f;

    private float targetStealth = 1f;
    private float targetCombat = 0f;
    private float targetFinisher = 0f;

    private float currentDucking = 1f;
    private bool isFinisherActive = false;

    void Start()
    {
        stealthTrack.volume = 1f;
        combatTrack.volume = 0f;
        finisherTrack.volume = 0f;
    }

    void Update()
    {
        currentDucking = Mathf.MoveTowards(currentDucking, 1f, Time.deltaTime * duckingRecoverySpeed);

        stealthTrack.volume = Mathf.Lerp(stealthTrack.volume, targetStealth * currentDucking, Time.deltaTime * fadeSpeed);
        combatTrack.volume = Mathf.Lerp(combatTrack.volume, targetCombat * currentDucking, Time.deltaTime * fadeSpeed);
        finisherTrack.volume = Mathf.Lerp(finisherTrack.volume, targetFinisher * currentDucking, Time.deltaTime * fadeSpeed);
    }

    public void SwitchToCombat()
    {
        if (isFinisherActive) return;

        targetStealth = 0f;
        targetCombat = 1f;
        targetFinisher = 0f;
    }

    public void SwitchToStealth()
    {
        if (isFinisherActive) return;

        targetStealth = 1f;
        targetCombat = 0f;
        targetFinisher = 0f;
    }

    public void PlayFinisher()
    {
        targetStealth = 0f;
        targetCombat = 0f;
        targetFinisher = 1f;

        isFinisherActive = true;

        CancelInvoke("EndFinisher");
        Invoke("EndFinisher", 6f);
    }

    private void EndFinisher()
    {
        isFinisherActive = false;
        SwitchToCombat();
    }

    public void DuckMusic()
    {
        currentDucking = duckingMultiplier;
    }
}