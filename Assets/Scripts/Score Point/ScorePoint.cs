using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ScorePoint : MonoBehaviour
{
  [Header("Attributes")]
  public GameObject target;
  public float speed = 25f;
  public float endTolerance = 0.1f;
  public float distanceToCenter = 0.5f;
  public bool flipCenter = false;
  public float lifeTime = 2f;

  [Header("SFX")]
  public float scorePitchStep = 0.05f;
  public float maxScorePitch = 1.3f;
  public AudioClip scoreSound;

  [Header("Objects")]
  public GameObject projection;
  public TrailRenderer trail;

  [Header("Readings")]
  public float currentScorePitch;
  public Vector2 end;
  public Vector2 start;
  public Vector2 center;
  public Vector2 dir;

  public Action OnEnd;

  private Coroutine decayRoutine;

  private void Update()
  {
    Move();
  }

  private void OnEnable()
  {
    trail.emitting = true;
    decayRoutine = StartCoroutine(Decaying());
  }

  private void OnDisable()
  {
    trail.Clear();
    trail.emitting = false;

    if (decayRoutine != null)
    {
      StopCoroutine(decayRoutine);
    }
  }

  public void PlayScoreSound()
  {
    currentScorePitch = Mathf.Max(1f, (currentScorePitch + scorePitchStep) % maxScorePitch);
    // SoundFXManager.instance.PlaySoundFXClip(scoreSound, transform, 0.6f, pitch: currentScorePitch);
  }

  public void Move()
  {
    if (target == null) return;
    float dis = Vector2.Distance(target.transform.position, transform.position);

    if (dis <= endTolerance)
    {
      RemoveTarget();
      OnEnd?.Invoke();
      return;
    }

    float t = FindT(start, end, transform.position);

    Vector2 projectedPos = Projecting(start, end, center, t);
    projection.transform.position = projectedPos;

    transform.position = (Vector2)transform.position + Time.deltaTime * speed * dir;
  }

  public void SetTarget(GameObject target)
  {
    this.target = target;

    end = target.transform.position;
    start = transform.position;

    dir = (end - start).normalized;
    Vector2 p = new Vector2(dir.x, -dir.y).normalized * distanceToCenter;

    center = dir / 2f + p * (flipCenter ? -1 : 1);
  }

  public void RemoveTarget()
  {
    target = null;
  }

  private Vector2 Projecting(Vector3 start, Vector3 end, Vector3 center, float t)
  {
    var startRelativeCenter = start - center;
    var endRelativeCenter = end - center;

    return Vector3.Slerp(startRelativeCenter, endRelativeCenter, t) + center;
  }


  private float FindT(Vector2 a, Vector2 b, Vector2 result)
  {
    if (Mathf.Abs(b.x - a.x) > Mathf.Abs(b.y - a.y))
    {
      return (result.x - a.x) / (b.x - a.x);
    }
    else
    {
      return (result.y - a.y) / (b.y - a.y);
    }
  }

  // Source: https://gist.github.com/Matthew-J-Spencer/9044a711cddc4340c6d2aa0656a15d2a
  IEnumerable<Vector3> EvaluateSlerpPoints(Vector3 start, Vector3 end, Vector3 center, int count = 10)
  {
    var startRelativeCenter = start - center;
    var endRelativeCenter = end - center;

    var f = 1f / count;

    for (var i = 0f; i < 1 + f; i += f)
    {
      yield return Vector3.Slerp(startRelativeCenter, endRelativeCenter, i) + center;
    }
  }

  private IEnumerator Decaying()
  {
    yield return new WaitForSeconds(lifeTime);
    OnEnd?.Invoke();

    if (gameObject.activeSelf)
    {
      ScorePointPool.Instance.pool.Release(this);
    }
  }
}
