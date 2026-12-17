using System;
using System.Diagnostics;
using UnityEngine;
using Random = UnityEngine.Random;
public class TerrainGenerator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int sizeX = 100;
    [SerializeField] private int sizeZ = 100;
    [SerializeField] private float cellSize = 1f;

    [SerializeField] private float scale = 20f;
    [SerializeField] private float maxHeight = 10f;
    [SerializeField] private int octaves = 4;
    [SerializeField] private float persistance = 20f;
    [SerializeField] private float lacunarity = 20f;
    [SerializeField] private Vector2 offset;
    [SerializeField] private bool randomSeed = true;

    void Start()
    {

        if (randomSeed)
        {
            int seedX = Random.Range(0, 1000);
            int seedZ = Random.Range(0, 1000);
            offset.x = seedX;
            offset.y = seedZ;

        }
        GenerateMesh();
    }

    // Update is called once per frame

    void GenerateMesh()
    {
        Mesh mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        Vector3[] vertices = new Vector3[(sizeX + 1) * (sizeZ + 1)];
        int[] triangles = new int[sizeX * sizeZ * 6];
        Vector2[] uvList = new Vector2[vertices.Length];

        for (int x = 0; x <= sizeX; x++)
        {
            for (int z = 0; z <= sizeZ; z++) 
            {
                int index = z * (sizeX + 1) + x;
                float y = Noise(x, z) * maxHeight;
                vertices[index] = new Vector3(
                    (x - sizeX / 2f) * cellSize, 
                    y, 
                    (z - sizeZ / 2f) * cellSize);
                uvList[index] = new Vector2((float)x / sizeX, (float)z / sizeZ);
            }
        }

        int triangleIndex = 0;
        for (int x = 0; x < sizeX; x++)
        {
            for (int z = 0; z < sizeZ; z++)
            {
                int index = z * (sizeX + 1) + x;
                triangles[triangleIndex++] = index;
                triangles[triangleIndex++] = index + sizeX + 1;
                triangles[triangleIndex++] = index + 1;
                triangles[triangleIndex++] = index + 1;
                triangles[triangleIndex++] = index + sizeX + 1;
                triangles[triangleIndex++] = index + sizeX + 2;
            }
        }
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvList;
        mesh.RecalculateNormals();
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null)
            meshCollider.sharedMesh = mesh;
    }

    float Noise(int x, int z)
    {
        float amplitude = 1f;
        float frequency = 1f;
        float noiseValue = 0f;
        float maxValue = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (x / (float)sizeX * scale + offset.x) * frequency;
            float sampleZ = (z / (float)sizeZ * scale + offset.y) * frequency;

            noiseValue += Mathf.PerlinNoise(sampleX, sampleZ) * amplitude;
            maxValue += amplitude;

            amplitude *= persistance;
            frequency *= lacunarity;
        }

        return noiseValue / maxValue;
    }
}
