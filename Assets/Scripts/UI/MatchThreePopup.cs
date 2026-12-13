using System;
using System.Collections;
using UnityEngine;

public class MatchThreePopup : MonoBehaviour
{
  private static readonly int DefaultHash = Animator.StringToHash("Default");
  private static readonly int PlayHash = Animator.StringToHash("Play");

  [Header("SFX")]
  public AudioClip matchThreeSound;

  [Header("Animators")]
  public float animDuration = 3f;
  public StickerUI sticker;
  public Animator backgroundAnimator;

  public void Play()
  {
    sticker.Open();

    PlayMatchThreeSound();

    if (backgroundAnimator != null)
    {
      backgroundAnimator.Play(PlayHash);
    }
  
    StartCoroutine(DelayStop(animDuration, Stop));
  }

  private void Stop()
  {
    sticker.Close();

    if (backgroundAnimator != null)
    {
      backgroundAnimator.Play(DefaultHash);
    }
  }

  private void PlayMatchThreeSound()
  {
    SoundFXManager.Instance.PlaySoundFXClip(matchThreeSound, transform, 0.5f, pitch: 1f);
  }

  private IEnumerator DelayStop(float time, Action action)
  {
    yield return new WaitForSeconds(time);
    action?.Invoke();
  }
}
