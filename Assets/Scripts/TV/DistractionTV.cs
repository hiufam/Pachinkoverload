using System;
using System.Collections;
using UnityEngine;

public class DistractionTV : MonoBehaviour
{
  private static readonly int StaticHash = Animator.StringToHash("Static");
  private static readonly int RandomClip1Hash = Animator.StringToHash("Random Clip 1");
  private static readonly int RandomClip2Hash = Animator.StringToHash("Random Clip 2");
  private static readonly int RandomClip3Hash = Animator.StringToHash("Random Clip 3");
  private static readonly int RandomClip4Hash = Animator.StringToHash("Random Clip 4");
  private static readonly int RandomClip5Hash = Animator.StringToHash("Random Clip 5");
  private static readonly int WinHash = Animator.StringToHash("Win");
  private static readonly int LoseHash = Animator.StringToHash("Lose");

  [Header("Attributes")]
  public float staticTime = 1f;

  private Animator animator;
  private int randomClipsCount = 1;
  private int currentClipIndex = -1;
  private int[] clips = {RandomClip1Hash, RandomClip2Hash, RandomClip3Hash, RandomClip4Hash, RandomClip5Hash};

  private Coroutine animationDelayCoroutine;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  private void Start()
  {
    randomClipsCount = clips.Length;

    GameManager.Instance.OnRoundStart += PlayStatic;
    
    ContractManager.Instance.OnQuotaFailed += PlayLoseClip;
    ContractManager.Instance.OnQuotaCompleted += PlayWinClip;
  }

  private void PlayWinClip()
  {
    StopAnimationDelay();
    animator.Play(WinHash);
  }

  private void PlayLoseClip()
  {
    StopAnimationDelay();
    animator.Play(LoseHash);
  }

  private void PlayRandomClip()
  {
    int clipIndex = clips[NextClip()];

    animator.Play(clipIndex);

    AnimationClip[] animClips = animator.runtimeAnimatorController.animationClips;

    AnimationClip currenctClip = Array.Find(animClips, (clip) => Animator.StringToHash(clip.name) == clipIndex);

    float time = currenctClip.length;

    animationDelayCoroutine = StartCoroutine(Delay(time + 1f, PlayStatic));
  }

  private void PlayStatic()
  {
    animator.Play(StaticHash);

    animationDelayCoroutine = StartCoroutine(Delay(1f, PlayRandomClip));
  }

  private void StopAnimationDelay()
  {
    if (animationDelayCoroutine != null)
    {
      StopCoroutine(animationDelayCoroutine);
      animationDelayCoroutine = null;
    }
  }

  private int NextClip()
  {
    currentClipIndex = (currentClipIndex + 1) % randomClipsCount;
    return currentClipIndex;
  }

  private IEnumerator Delay(float time, Action action)
  {
    yield return new WaitForSeconds(time);
    action?.Invoke();
  }
}
