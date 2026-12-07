using UnityEngine;
using UnityEngine.Pool;

public class BallsPool : MonoBehaviour
{
  public ObjectPool<Ball> pool;
  public Ball ballPrefab;
  public int maxSize = 999;

  public static BallsPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<Ball>(
      createFunc: CreateItem,
      actionOnGet: OnGet,
      actionOnRelease: OnRelease,
      actionOnDestroy: OnDestroyItem,
      collectionCheck: true,   // helps catch double-release mistakes
      defaultCapacity: 10,
      maxSize: maxSize
    );
  }

  public void ReleaseAll()
  {
    pool.Clear();
  }

  // Creates a new pooled Ball the first time (and whenever the pool needs more).
  private Ball CreateItem()
  {
    Ball pooledObject = Instantiate(ballPrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(Ball pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(Ball pooledObject)
  {
    pooledObject.gameObject.SetActive(false);
  }

  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(Ball pooledObject)
  {
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(Ball pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
