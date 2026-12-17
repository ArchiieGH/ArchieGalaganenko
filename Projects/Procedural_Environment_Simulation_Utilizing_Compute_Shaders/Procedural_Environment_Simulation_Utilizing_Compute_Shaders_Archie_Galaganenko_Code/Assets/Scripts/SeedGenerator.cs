using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Random = UnityEngine.Random;

public class SeedGenerator : MonoBehaviour
{
    public GameObject treePrefab;
    public int numberOfTrees = 100;
    public static SpatialGrid spatialTreeGrid;
    public float areaSize = 50f;
    [SerializeField] private float competitionRadius = 3f;
    [SerializeField] private EnvironmentManager environment;
    
    void Start()
    {
        spatialTreeGrid = new SpatialGrid(competitionRadius);
        for (int i = 0; i < numberOfTrees; i++)
        {

            // Creates a random position
            float x = Random.Range(-areaSize, areaSize);
            float z = Random.Range(-areaSize, areaSize);
            float y = GetTerrainHeight(x, z);
            Vector3 position = new Vector3(x, y, z);

            // Creates an instance of a treePrefab, Quaternion.identity means no rotation
            GameObject obj = Instantiate(treePrefab, position, Quaternion.identity); 
            TreeComponent tree = obj.GetComponent<TreeComponent>();

            // Randomizes tree traits
            tree.Init(
                Random.Range(1f, 3f), // height
                Random.Range(0.3f, 0.8f), // trunk width
                Random.Range(0.8f, 2f), // foliage size
                Random.Range(0.01f, 0.05f), // moisture drain rate
                Random.Range(0.02f, 0.1f), // moisture fill rate
                environment
            );
            spatialTreeGrid.Add(tree);
        }
    }

    float GetTerrainHeight(float x, float z)
    {
        Vector3 origin = new Vector3(x, 1000f, z);
        Ray ray = new Ray(new Vector3(x, 1000f, z), Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            return hit.point.y;
        }
        return 0f;
    }
}
