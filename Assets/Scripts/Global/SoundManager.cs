using System.Collections;
using System.Collections.Generic;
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

    public static SoundManager Instance { get { return instance; } }
    public AudioClip MonsterBreathe { get { return monsterBreathe; } }
    public AudioClip MonsterWalk { get { return monsterWalk; } }
    public AudioClip MonsterRun { get { return monsterRun; } }
    public AudioClip MonsterEat { get { return monsterEat; } }
    public AudioClip LightFade { get { return lightFade; } }
    public AudioClip PlayerWalk { get { return playerWalk; } }
    public AudioClip PlayerKilled { get { return playerKilled; } }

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

    public void PlaySoundAtPosition(AudioClip clip, Vector3 position)
    {
        AudioSource audio = GetAvailableAudioSource();
        audio.transform.position = position;

        audio.clip = clip;
        audio.gameObject.SetActive(true);
        audio.PlayOneShot(audio.clip, 1f);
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