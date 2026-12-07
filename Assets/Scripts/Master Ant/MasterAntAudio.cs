using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MasterAntAudio : MonoBehaviour
{
    [SerializeField] private AudioClip _walkClip;
    [SerializeField] private AudioClip _pushClip;
    [SerializeField] private AudioClip _eatClip;

    public LoopableClip PushLoopableClip { get; private set; }
    public LoopableClip EatLoopableClip { get; private set; }

    private List<LoopableClip> loopableClips = new List<LoopableClip>();
    private AudioSource _audioS;
    private void Awake()
    {
        _audioS = GetComponent<AudioSource>();
        StopWalkingClipLoop();
        if (_pushClip == null) return;
        PushLoopableClip = new LoopableClip(_pushClip, _audioS);
        loopableClips.Add(PushLoopableClip);
        if (_eatClip == null) return;
        EatLoopableClip = new LoopableClip(_eatClip, _audioS);
        loopableClips.Add(EatLoopableClip);
    }
    public void StopWalkingClipLoop()
    {
        if (!_audioS.isPlaying) return;
        _audioS.clip = null;
        _audioS.loop = false;
        _audioS.Stop();
    }

    public void StartWalkingClipLoop()
    {
        if (_walkClip == null) return;
        if (_audioS.isPlaying) return;
        _audioS.clip = _walkClip;
        _audioS.loop = true;
        _audioS.Play();
    }

    public void StopAllAudios()
    {
        foreach(LoopableClip clip in loopableClips)
        {
            clip.StopLooping();
        }
        StopWalkingClipLoop();
    }
}

public class LoopableClip
{
    private AudioClip clip;
    private AudioSource source;
    private float clipStartTime;
    private bool isLooping;

    public LoopableClip(AudioClip clip, AudioSource source)
    {
        this.clip = clip;
        this.source = source;
        isLooping = false;
    }

    private bool IsClipPlaying()
    {
        if (Time.time - clipStartTime <= clip.length) return true;
        return false;
    }

    private void ResetStartTime()
    {
        this.clipStartTime = Time.time;
    }

    public void PlayOnce()
    {
        source.PlayOneShot(clip, source.volume);
        ResetStartTime();
    }

    public IEnumerator StartLooping()
    {
        if (isLooping) yield return null;
        isLooping = true;
        while(isLooping)
        {
            CheckToPlayAgain();
            yield return null;
        }
 
    }

    public void StopLooping()
    {
        isLooping = false;
    }

    private void CheckToPlayAgain()
    {
        if (!IsClipPlaying())
        {
            PlayOnce();
        }
    }
}
