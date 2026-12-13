using System.Collections;
using UnityEngine;

public class Pin : MonoBehaviour
{
  [Header("Attributes")]
  public int point = 0;
  public float rewardPinInterval = 2f;
  public float rewardPinChance = 0.2f;
  public bool isNormalReward = false;
  public bool isStartReward = false;
  public Color rewardColor;
  public Color startRewardColor;
  public Color impactColor;
  public Color defaultColor;

  [Header("SFX")]
  public AudioClip dingSound;

  [Header("Objects")]
  public SpriteRenderer sprite;

  private Coroutine flickerCoroutine;
  private Coroutine normalRewardCoroutine;

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart; 
  }

  private void OnRoundStart()
  {
    if (ItemsManager.Instance.HasItem(ItemType.AllRewardingPinsAtStart))
    {
      isStartReward = true;
      sprite.color = startRewardColor;
    }

    if (ItemsManager.Instance.HasItem(ItemType.RewardingPins))
    {
      StartRewardChance();
    }
  }

  private void OnRoundEnd()
  {
    StopRewardChance();
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    StartFlicker();
    StartRewardHit();
  }

  private void StartRewardHit()
  {
    if (isStartReward)
    {
      QuotaManager.Instance.AddPoint(4);

      ScorePoint scorePoint = ScorePointPool.Instance.pool.Get();

      scorePoint.transform.position = transform.position;
      scorePoint.SetTarget(ContractManager.Instance.collector);

      isStartReward = false;
    }

    if (isNormalReward)
    {
      QuotaManager.Instance.AddPoint(1);

      ScorePoint scorePoint = ScorePointPool.Instance.pool.Get();

      scorePoint.transform.position = transform.position;
      scorePoint.SetTarget(ContractManager.Instance.collector);

      isNormalReward = false;
    }
  }

  private void StartFlicker()
  {
    if (flickerCoroutine == null)
    {
      flickerCoroutine = StartCoroutine(Flicker(defaultColor));
    }
  }

  private void StartRewardChance()
  {
    if (normalRewardCoroutine == null)
    {
      normalRewardCoroutine = StartCoroutine(RewardChance(rewardPinInterval, rewardPinChance));
    }
  }

  private void StopRewardChance()
  {
    if (normalRewardCoroutine != null)
    {
      StopCoroutine(normalRewardCoroutine);
      normalRewardCoroutine = null;
    }
  }

  private IEnumerator Flicker(Color endColor, float time = 0.1f)
  {
    sprite.color = impactColor;

    SoundFXManager.Instance.PlaySoundFXClip(dingSound, transform, 0.4f, pitch: new(1f, 1.2f));

    yield return new WaitForSeconds(time);
    sprite.color = endColor;

    flickerCoroutine = null;
  }

  private IEnumerator RewardChance(float time, float chance)
  {
    float elapsedTime = 0f;

    while (elapsedTime < time)
    {
      yield return new WaitWhile(() => isStartReward || isNormalReward);

      elapsedTime += Time.deltaTime;

      if (elapsedTime >= time)
      {
        float value = UnityEngine.Random.value;
        if (value <= chance)
        {
          isNormalReward = true;
          sprite.color = rewardColor;
        }
        elapsedTime = 0f;
      }

      yield return null;
    }
  }
}
