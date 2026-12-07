using UnityEngine;
using UnityEngine.Pool;

public class PinsPool : MonoBehaviour
{
  public ObjectPool<Pin> pool;
  public Pin pinPrefab;
  public int maxSize = 999;

  public static PinsPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<Pin>(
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

  // Creates a new pooled Pin the first time (and whenever the pool needs more).
  private Pin CreateItem()
  {
    Pin pooledObject = Instantiate(pinPrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(Pin pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(Pin pooledObject)
  {
    pooledObject.gameObject.SetActive(false);
  }

  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(Pin pooledObject)
  {
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(Pin pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
