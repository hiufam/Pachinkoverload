using System;
using System.Collections.Generic;
using UnityEngine;

public class PinsRegion : MonoBehaviour
{
  public struct PinsRegionDebugNode
  {
  }

  [Header("Attributes")]
  public float minimumDistanceBetweenObjects = 5f;
  public int randomSampling = 20;

  private float width = 0;
  private float height = 0;
  private RectTransform rectTransform;

  private void Awake()
  {
    rectTransform = GetComponent<RectTransform>();

    width = rectTransform.sizeDelta.x;
    height = rectTransform.sizeDelta.y;
  }

  private void Start()
  {
    PoissonDiskSampling(minimumDistanceBetweenObjects, randomSampling).ForEach((p) =>
    {
      Vector2 spawnPosition = p + (Vector2)rectTransform.position;

      Pin pin = PinsPool.Instance.pool.Get();
      pin.transform.position = spawnPosition;
    });
  }

  private List<Vector2> PoissonDiskSampling(float radius, int k)
  {
    int N = 2;

    List<Vector2> points = new List<Vector2>();    
    List<Vector2> active = new List<Vector2>();    

    Vector2 p0 = new Vector2(UnityEngine.Random.Range(0, width), UnityEngine.Random.Range(0, height));

    float cellSize = (float)(radius/Math.Sqrt(N));

    int nCellsWidth = (int)Math.Ceiling(width / cellSize) + 1;
    int nCellsHeight = (int)Math.Ceiling(height / cellSize) + 1;

    Vector2?[,] grid = new Vector2? [nCellsWidth, nCellsHeight];
    for (int i = 0; i < nCellsWidth; i++)
    {
      for (int j = 0; j < nCellsHeight; j++)
      {
        grid[i, j] = null;
      }
    }

    InsertPoint(grid, p0, cellSize);

    points.Add(p0);
    active.Add(p0);

    while (active.Count > 0)
    {
      int randomIndex = UnityEngine.Random.Range(0, active.Count);
      Vector2 currPoint = active[randomIndex];

      bool found = false;
      for (int tries = 0; tries < k; tries++)
      { 
        float theta = UnityEngine.Random.Range(0, 360);
        float newRadius = UnityEngine.Random.Range(radius, radius * 2);

        float pNewX = (float)(currPoint.x + newRadius * Math.Cos(Mathf.Deg2Rad * theta));
        float pNewY = (float)(currPoint.y + newRadius * Math.Sin(Mathf.Deg2Rad * theta));
      
        Vector2 pointNew = new Vector2(pNewX, pNewY);

        if (!IsValidPoint(grid, nCellsWidth, nCellsHeight, pointNew, radius, cellSize))
        {
          continue;
        }

        points.Add(pointNew);
        InsertPoint(grid, pointNew, cellSize);
        active.Add(pointNew);
        found = true;
        break;
      }

      if (!found)
      {
        active.RemoveAt(randomIndex);
      }
    }

    return points;
  }

  private bool IsValidPoint(Vector2?[,] grid, int gWidth, int gHeight, Vector2 point, float radius, float cellSize)
  {
    if (point.x < 0 || point.x >= width || point.y < 0 || point.y >= height)
    {
      return false;
    }

    int xIndex = (int)Math.Floor(point.x / cellSize);
    int yIndex = (int)Math.Floor(point.y / cellSize);

    int i0 = Math.Max(xIndex - 1, 0);
    int i1 = Math.Min(xIndex + 1, gWidth - 1);
    int j0 = Math.Max(yIndex - 1, 0);
    int j1 = Math.Min(yIndex + 1, gHeight - 1);

    for (int i = i0; i <= i1; i++)
    {
      for (int j = j0; j <= j1; j++)
      {
        if (grid[i, j] != null)
        {
          Vector2 potentialSamplePoint = (Vector2)grid[i, j]; 
          if (Vector2.Distance(potentialSamplePoint, point) < radius)
          {
            return false;
          }
        }
      }
    }

    return true;
  }


  private void InsertPoint(Vector2?[,] grid, Vector2 point, float cellSize)
  {
    int xIndex = (int)Math.Floor(point.x / cellSize);
    int yIndex = (int)Math.Floor(point.y / cellSize);

    grid[xIndex, yIndex] = point;
  }
}