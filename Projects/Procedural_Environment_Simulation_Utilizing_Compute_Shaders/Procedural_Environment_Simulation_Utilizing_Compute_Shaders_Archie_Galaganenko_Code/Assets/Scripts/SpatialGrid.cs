using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

public class SpatialGrid : MonoBehaviour
{
    private Dictionary<Vector2Int, List<TreeComponent>> grid;
    private float cellSize;

    public SpatialGrid(float cellSize)
    {
        this.cellSize = cellSize;
        grid = new Dictionary<Vector2Int, List<TreeComponent>>();
    }

    // Convert environment position to grid cell
    private Vector2Int GetCell(Vector3 position)
    {
        return new Vector2Int(
            Mathf.FloorToInt(position.x / cellSize),
            Mathf.FloorToInt(position.y / cellSize)
        );

    }

    public float GetCellSize()
    {
        return cellSize;
    }

    // Add tree to grid
    public void Add(TreeComponent tree)
    {
        Vector2Int cell = GetCell(tree.transform.position);

        if (!grid.ContainsKey(cell))
        {
            grid[cell] = new List<TreeComponent>();
        }

        grid[cell].Add(tree);
    }

    public void Remove(TreeComponent tree)
    {
        Vector2Int cell = GetCell((tree.transform.position));

        if (grid.ContainsKey(cell)) 
        {
            grid[cell].Remove(tree);
        }
    }

    public List<TreeComponent> GetNearbyTreeList(Vector3 position, float radius)
    {
        List<TreeComponent> nearbyTreeList = new List<TreeComponent>();
        int cellRadius = Mathf.CeilToInt(radius / cellSize);
        Vector2Int centre = GetCell(position);

        for (int x = -cellRadius; x <= cellRadius; x++)
        {
            for (int y = -cellRadius; y <= cellRadius; y++)
            {
                Vector2Int cell = new Vector2Int(
                        centre.x + x,
                        centre.y + y
                );

                if (grid.ContainsKey(cell))
                {
                    nearbyTreeList.AddRange(grid[cell]);
                }
            }
        }
        return nearbyTreeList;
    }

}