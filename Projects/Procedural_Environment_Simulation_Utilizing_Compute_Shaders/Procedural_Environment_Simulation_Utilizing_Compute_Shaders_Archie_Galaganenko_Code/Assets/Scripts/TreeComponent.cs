using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Threading;
using UnityEngine;
using Random = UnityEngine.Random;


public class TreeComponent : MonoBehaviour
{

    // Core traits
    private float height;
    private float trunkWidth;
    private float foliageSize;
    private float moisture;
    private float moistureDrainRate;
    private float moistureFillRate;
    [SerializeField] public float health = 1f;
    public float growthRate = 1f;

    private Transform trunk;
    private Transform foliage;

    Color healthy = Color.green;
    Color unhealthy = new Color(0.5f, 0.3f, 0.1f);
    private MaterialPropertyBlock propertyBlock;
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");
    Renderer foliageRenderer;

    private EnvironmentManager environment;

    void Awake()
    {
        trunk = transform.Find("Trunk");
        foliage = transform.Find("Foliage");
        foliageRenderer = foliage.GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    public void Init(float height, float trunkWidth, float foliageSize, float moistureDrainRate, float moistureFillRate, EnvironmentManager environment)
    {
        this.height = height;
        this.trunkWidth = trunkWidth;
        this.foliageSize = foliageSize;
        this.moisture = 1f;
        this.moistureDrainRate = moistureDrainRate;
        this.moistureFillRate = moistureFillRate;
        this.environment = environment;

        ApplyVisuals();
    }

    void Update()
    {
        //UpdateMoisture();
        //Grow();
        //ApplyVisuals();
    }

    void Grow()
    {
        float sunlightFactor = environment.sunlight;

        //int nearbyCount = SeedGenerator.spatialTreeGrid.length();
        float competitionFactor = GetCompetitionFactor();
        float moistureFactor = Mathf.Lerp(0.2f, 1f, moisture);

        float growth = growthRate * sunlightFactor * competitionFactor * moistureFactor;

        health += (sunlightFactor - 0.3f) * Time.deltaTime;
        health = Mathf.Clamp01(health);

        height += growth * Time.deltaTime;

    }

    void UpdateMoisture()
    {
        if (environment.isRaining)
        {
            moisture += environment.rainIntensity * moistureFillRate * Time.deltaTime;
        }
        else 
        {
            moisture -= moistureDrainRate * Time.deltaTime;
        }

        moisture = Mathf.Clamp01(moisture);
    }

    void OnEnable()
    {
       SeedGenerator.spatialTreeGrid?.Add(this);
    }

    void OnDisable()
    {
       SeedGenerator.spatialTreeGrid?.Remove(this);
    }

    public void ApplyVisuals()
    {
        trunk.localScale = new Vector3(trunkWidth, height, trunkWidth);
        trunk.localPosition = new Vector3(0, height, 0);

        foliage.localScale = Vector3.one * foliageSize;
        foliage.localPosition = new Vector3(0, height * 2, 0);

        foliageRenderer.material.color = Color.Lerp(unhealthy, healthy, health);
    }

    float GetCompetitionFactor()
    {
        float radius = 3f;
        List<TreeComponent> nearbyTreeList = SeedGenerator.spatialTreeGrid.GetNearbyTreeList(transform.position, radius);
        float shading = 0f;

        foreach (TreeComponent tree in nearbyTreeList)
        {
            if (tree == this)
            {
                continue;
            }

            float sqrDistance = (transform.position - tree.transform.position).sqrMagnitude;
            if (sqrDistance < SeedGenerator.spatialTreeGrid.GetCellSize() * radius)
            {
                float heightDiff = tree.height - height;
                if (heightDiff > 0)
                {
                    shading += heightDiff / height;
                }
            }
        }

        return 1f / (1f + shading);
    }

    public TreeData GetTreeData()
    {
        return new TreeData
        {
            position = transform.position,
            padding = 0f,
            height = height,
            health = health,
            moisture = moisture,
            growthRate = growthRate,
            moistureDrainRate = moistureDrainRate,
            moistureFillRate = moistureFillRate,
            trunkWidth = trunkWidth,
            foliageSize = foliageSize
        };
    }


    public void ApplyFromData(TreeData data)
    {
        health = data.health;
        moisture = data.moisture;
        float currentHeight = data.height;

        trunk.localScale = new Vector3(data.trunkWidth, currentHeight, data.trunkWidth);
        trunk.localPosition = new Vector3(0, currentHeight, 0);
        foliage.localScale = Vector3.one * data.foliageSize;
        foliage.localPosition = new Vector3(0, currentHeight * 2, 0);

        propertyBlock.SetColor(ColorProperty, Color.Lerp(unhealthy, healthy, health));
        foliageRenderer.SetPropertyBlock(propertyBlock);
         
    }
}
