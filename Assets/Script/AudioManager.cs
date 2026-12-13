using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Combat Sounds")]
    public AudioClip shootSound;
    public AudioClip playerHitSound;
    public AudioClip playerDeathSound;
    public AudioClip skeletonDeathSound;

    [Header("Magnetic Sounds")]
    public AudioClip magneticSound;
    public AudioClip healSound;
    public AudioClip separationSound;

    [Header("Power Up Sounds")]
    public AudioClip pickupSound;
    public AudioClip shieldHitSound;
    public AudioClip shockwaveSound;

    [Header("Environment Sounds")]
public AudioClip teleportSound;
public AudioClip skeletonSpawnSound;

    [Header("Maximum Sound Durations (seconds)")]
    [Min(0.01f)] public float shootLimit = 0.18f;
    [Min(0.01f)] public float playerHitLimit = 0.30f;
    [Min(0.01f)] public float playerDeathLimit = 0.65f;
    [Min(0.01f)] public float skeletonDeathLimit = 0.35f;
    [Min(0.01f)] public float magneticLimit = 1f;
    [Min(0.01f)] public float healLimit = 0.4f;
    [Min(0.01f)] public float separationLimit = 0.3f;
    [Min(0.01f)] public float pickupLimit = 0.35f;
    [Min(0.01f)] public float shieldHitLimit = 0.3f;
    [Min(0.01f)] public float shockwaveLimit = 0.4f;
    [Range(0.5f, 2f)] public float shootPitch = 1f;

    private AudioSource source;

    private class SoundVoice
    {
        public AudioSource audio;
        public double stopAt;
    }

    private readonly Dictionary<AudioClip, SoundVoice> voices =
        new Dictionary<AudioClip, SoundVoice>();

    private void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
    }

    private float GetLimit(AudioClip clip)
    {
        if (clip == shootSound) return shootLimit;
        if (clip == playerHitSound) return playerHitLimit;
        if (clip == playerDeathSound) return playerDeathLimit;
        if (clip == skeletonDeathSound) return skeletonDeathLimit;
        if (clip == magneticSound) return magneticLimit;
        if (clip == healSound) return healLimit;
        if (clip == separationSound) return separationLimit;
        if (clip == pickupSound) return pickupLimit;
        if (clip == shieldHitSound) return shieldHitLimit;
        if (clip == shockwaveSound) return shockwaveLimit;
        return 0.4f;
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null || source == null || !isActiveAndEnabled)
            return;

        if (!voices.TryGetValue(clip, out SoundVoice voice))
        {
            voice = new SoundVoice();
            voice.audio = gameObject.AddComponent<AudioSource>();
            voice.audio.playOnAwake = false;
            voice.audio.loop = false;
            voice.audio.spatialBlend = 0f;
            voices.Add(clip, voice);
        }

        double now = AudioSettings.dspTime;
        // Aynı ses üst üste binmesin; farklı sesler çalabilir.
        if (voice.audio.isPlaying && now < voice.stopAt)
            return;

        voice.audio.Stop();
        voice.audio.clip = clip;
        voice.audio.outputAudioMixerGroup = source.outputAudioMixerGroup;
        voice.audio.mute = source.mute;
        voice.audio.volume = Mathf.Clamp01(source.volume * volume);
        voice.audio.pitch = clip == shootSound
            ? shootPitch : source.pitch;
        voice.stopAt = now + Mathf.Max(0.01f, GetLimit(clip));
        voice.audio.Play();
    }

    private void Update()
    {
        double now = AudioSettings.dspTime;
        foreach (SoundVoice voice in voices.Values)
        {
            if (voice.audio.isPlaying && now >= voice.stopAt)
                voice.audio.Stop();
        }
    }

    private void OnDisable()
    {
        foreach (SoundVoice voice in voices.Values)
            if (voice.audio != null)
                voice.audio.Stop();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
