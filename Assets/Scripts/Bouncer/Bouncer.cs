using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class Bouncer : MonoBehaviour
{
  [Header("Attributes")]
  public bool allowHit = false;
  public float hitSetInterval = 3f;
  public int hitCount = 10;
  public int2 hitCountRange = new(10, 50);

  [Header("SFX")]
  public AudioClip dingSound;

  [Header("Objects")]
  public TextMeshPro hitDiplay;

  [Header("Debug")]
  public bool isRestocking = false;

  private Coroutine restockCoroutine;

  private void Start()
  {
    GameManager.Instance.OnRoundStart += OnRoundStart;
  }

  private void OnRoundStart()
  {
    allowHit = ItemsManager.Instance.HasItem(ItemType.SilverPinsPoint);

    if (allowHit)
    {
      hitDiplay.gameObject.SetActive(true);
      hitCount = UnityEngine.Random.Range(hitCountRange.x, hitCountRange.y + 1);

      SetHitCountText();
    }
  }

  private void OnCollisionEnter2D(Collision2D collision)
  {
    if (!allowHit || hitCount <= 0) return;

    if (collision.gameObject.TryGetComponent(out Ball ball))
    {
      hitCount -= 1;
      QuotaManager.Instance.AddPoint(2);

      ScorePoint scorePoint = ScorePointPool.Instance.pool.Get();

      scorePoint.transform.position = transform.position;
      scorePoint.SetTarget(ContractManager.Instance.collector);

      SetHitCountText();

      SoundFXManager.Instance.PlaySoundFXClip(dingSound, transform, 0.4f, pitch: new(1f, 1.1f));
    }

    if (hitCount <= 0 && !isRestocking)
    {
      StartRestock();
    }
  }

  private void SetHitCountText()
  {
    hitDiplay.SetText(string.Format("{0}", hitCount.ToString()));
  }

  private void StartRestock()
  {
    if (hitCount > 0) return;

    if (restockCoroutine != null)
    {
      StopCoroutine(restockCoroutine);
      restockCoroutine = null;
    }

    restockCoroutine = StartCoroutine(Restock(hitSetInterval));
  }


  private IEnumerator Restock(float time)
  {
    isRestocking = true;
    
    yield return new WaitForSeconds(time);
    hitCount = UnityEngine.Random.Range(hitCountRange.x, hitCountRange.y + 1);

    SetHitCountText();
    
    isRestocking = false;
  }
}
