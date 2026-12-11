using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private static SoundManager instance = null;

    [SerializeField] private AudioClip monsterBreathe;
    [SerializeField] private AudioClip monsterWalk;
    [SerializeField] private AudioClip monsterRun;
    [SerializeField] private AudioClip monsterEat;
    [SerializeField] private AudioClip lightFade;
    [SerializeField] private AudioClip playerWalk;
    [SerializeField] private AudioClip playerKilled;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip exitMusic;
    [SerializeField] private AudioSource musicSource;

    public static SoundManager Instance { get { return instance; } }
    public AudioClip MonsterBreathe { get { return monsterBreathe; } }
    public AudioClip MonsterWalk { get { return monsterWalk; } }
    public AudioClip MonsterRun { get { return monsterRun; } }
    public AudioClip MonsterEat { get { return monsterEat; } }
    public AudioClip LightFade { get { return lightFade; } }
    public AudioClip PlayerWalk { get { return playerWalk; } }
    public AudioClip PlayerKilled { get { return playerKilled; } }
    public AudioClip GameMusic { get { return gameMusic; } }
    public AudioClip ExitMusic { get { return exitMusic; } }

    private const int MAX_AUDIO_POOL_SIZE = 10;
    private List<AudioSource> audioPool = new List<AudioSource>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Pool.ObjectPool_1.html
        CreateItem();
    }
    void Update()
    {
        foreach (AudioSource source in audioPool)
        {
            if (source != null && !source.isPlaying)
            {
                source.clip = null;
                source.gameObject.SetActive(false);
            }
        }
    }
    //https://discussions.unity.com/t/fade-out-audio-source/585912 //méthode FadeOut
    private IEnumerator FadeOut(AudioSource audioSource, float FadeTime)
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / FadeTime;
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
    }
    private IEnumerator FadeIn(AudioSource audioSource, float fadeTime, float volume)
    {
        float endVolume = volume;

        audioSource.volume = 0;
        audioSource.Play();

        while (audioSource.volume < endVolume)
        {
            audioSource.volume += endVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        audioSource.volume = endVolume;
    }
    public void ChangeMusic(AudioClip newMusic, float fadeTime, float volume)
    {
        StopCoroutine("ChangeMusicCoroutine");

        if (musicSource == null)
        {
            //https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/camera/main
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
            {
                Debug.LogError("Cannot find Main Camera.");
                return;
            }

            musicSource = mainCamera.GetComponent<AudioSource>();

            if (musicSource == null)
            {
                Debug.LogError("Cannot find AudioSource!");
                return;
            }
        }

        StartCoroutine(ChangeMusicCoroutine(newMusic, fadeTime, volume));
    }

    private IEnumerator ChangeMusicCoroutine(AudioClip newMusic, float fadeTime, float volume)
    {
        if (musicSource.isPlaying)
        {
            yield return StartCoroutine(FadeOut(musicSource, fadeTime));
        }

        musicSource.clip = newMusic;
        musicSource.loop = true;
        yield return StartCoroutine(FadeIn(musicSource, fadeTime, volume));
    }

    public void PlaySoundAtPosition(AudioClip clip, Vector3 position, float volume)
    {
        AudioSource audio = GetAvailableAudioSource();
        audio.transform.position = position;

        audio.clip = clip;
        audio.gameObject.SetActive(true);
        audio.PlayOneShot(audio.clip, volume);
    }

    //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Pool.ObjectPool_1.html
    private void CreateItem()
    {
        //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Pool.ListPool_1.html
        for (int i = 0; i < MAX_AUDIO_POOL_SIZE; i++)
        {
            GameObject tempAudio = new GameObject("TempAudio");
            tempAudio.transform.SetParent(transform);
            tempAudio.SetActive(false);

            AudioSource source = tempAudio.AddComponent<AudioSource>();
            source.spatialBlend = 0.5f;
            audioPool.Add(source);
        }
    }
    //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Pool.ObjectPool_1.html
    private AudioSource GetAvailableAudioSource()
    {
        foreach (AudioSource source in audioPool)
        {
            //https://discussions.unity.com/t/checking-if-a-gameobject-is-active/644753/4
            if (source != null && !source.gameObject.activeSelf)
            {
                return source;
            }
        }
        return null;
    }
}