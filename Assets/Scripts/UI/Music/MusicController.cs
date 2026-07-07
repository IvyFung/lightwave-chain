using UnityEngine;
using System.Collections;

public class Music : MonoBehaviour
{
  public AudioSource audioSource;
  public enum Type { None, Background1, Background2 };
  public static Music instance;

  [HideInInspector]
  public AudioClip[] musicClips;

  private Type currentType = Type.None;

  private void Awake()
  {
    instance = this;
  }

  public bool IsMuted()
  {
    return !IsEnabled();
  }

  public bool IsEnabled()
  {
    if (SaveManager.Instance != null)
      return SaveManager.Instance.IsMusicEnabled();
    return PlayerPrefs.GetInt("music_enabled", 1) == 1;
  }

  public void SetEnabled(bool enabled, bool updateMusic = false)
  {
    if (SaveManager.Instance != null)
      SaveManager.Instance.SetMusicEnabled(enabled);
    else
      PlayerPrefs.SetInt("music_enabled", enabled ? 1 : 0);
    if (updateMusic)
         UpdSet();
  }

  public void ApplySettings()
  {
    UpdSet();
  }

  public void Play(Music.Type type)
  {
    if (type == Type.None) return;
    if (currentType != type || !audioSource.isPlaying)
    {
      StartCoroutine(Play6Mic(type));
    }
  }

  public void Play()
  {
    Play(currentType);
  }

  public void Stop()
  {
    audioSource.Stop();
  }

  private IEnumerator Play6Mic(Music.Type type)
  {
    while (audioSource.volume >= 0.1f)
    {
      audioSource.volume -= 0.2f;
      yield return new WaitForSeconds(0.1f);
    }
    audioSource.Stop();
    currentType = type;
    audioSource.clip = musicClips[(int)type];
    if (IsEnabled())
    {
      audioSource.Play();
    }
    audioSource.volume = 1;
  }

  private void UpdSet()
  {
    if (audioSource == null) return;
    if (IsEnabled())
      Play();
    else
      audioSource.Stop();
  }
}
