using System.Collections;
using UnityEngine;

public class Pin : MonoBehaviour
{
  [Header("Attributes")]
  public int point = 0;
  public bool isStartReward = false;
  public Color rewardColor;
  public Color startRewardColor;
  public Color impactColor;
  public Color defaultColor;

  [Header("Objects")]
  public SpriteRenderer sprite;

  private Coroutine flickerCoroutine;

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
      isStartReward = false;
    }
  }

  private void StartFlicker()
  {
    if (flickerCoroutine == null)
    {
      flickerCoroutine = StartCoroutine(Flicker(defaultColor));
    }
  }

  private IEnumerator Flicker(Color endColor, float time = 0.1f)
  {
    sprite.color = impactColor;
    yield return new WaitForSeconds(time);
    sprite.color = endColor;

    flickerCoroutine = null;
  }
}
