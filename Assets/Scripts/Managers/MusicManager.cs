using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
   public static MusicManager Instance { get; private set; }
    private AudioSource audioSource;

    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip levelMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            audioSource = GetComponent<AudioSource>();
            DontDestroyOnLoad(gameObject);
        }
        else { Destroy(gameObject); }
    }

    public void PlayMenuMusic()
    {
        if (audioSource.clip == menuMusic) return; 
        audioSource.clip = menuMusic;
        audioSource.Play();
    }

    public void PlayLevelMusic()
    {
        if (audioSource.clip == levelMusic) return;
        audioSource.clip = levelMusic;
        audioSource.Play();
    }
}
