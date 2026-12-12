using System;
using System.Collections;
using UnityEngine;

public class MatchThreePopup : MonoBehaviour
{
  private static readonly int DefaultHash = Animator.StringToHash("Default");
  private static readonly int PlayHash = Animator.StringToHash("Play");

  [Header("Animators")]
  public float animDuration = 3f;
  public StickerUI sticker;
  public Animator backgroundAnimator;

  public void Play()
  {
    sticker.Open();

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

  private IEnumerator DelayStop(float time, Action action)
  {
    yield return new WaitForSeconds(time);
    action?.Invoke();
  }
}
