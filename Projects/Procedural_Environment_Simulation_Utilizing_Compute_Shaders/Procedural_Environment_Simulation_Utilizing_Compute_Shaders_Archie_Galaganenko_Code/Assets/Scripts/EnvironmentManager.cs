using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.UI;

public class EnvironmentManager : MonoBehaviour
{

    public float sunlight = 1f;
    public float rainIntensity = 1f;
    public bool isRaining = false;
    public float seasonTime; // keeps increasing

    [SerializeField, Range(1f, 20f)] public float seasonLength = 10f;
    [SerializeField] public float timeScale = 1f; // speed of seasons
    [SerializeField] private float season;

    [SerializeField] private Color summerColor = Color.yellow;
    [SerializeField] private Color autumnColor = new Color(1f, 0.5f, 0f); // orange
    [SerializeField] private Color winterColor = new Color(0.6f, 0.8f, 1f); // light blue
    [SerializeField] private Color springColor = Color.green;
    [SerializeField] private Image rainOverlay;
    [SerializeField] private float maxRainDim = 0.8f;
    
    private Camera mainCamera;
    private float rainTimer = 0f;
    private Color currentBackgroundColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        mainCamera = Camera.main;
        currentBackgroundColor = springColor;
    }

    // Update is called once per frame
    void Update()
    {

        seasonTime += Time.deltaTime / seasonLength;
        season = (seasonTime + 0.25f) % 1f;

        UpdateSunlight();
        UpdateRain();
        UpdateBackground();
        UpdateRainOverlay();
        
    }

    void UpdateSunlight()
    {
        float angle = season * Mathf.PI * 2f;

        float cycle = (Mathf.Sin(angle - Mathf.PI / 2f) + 1f) * 0.5f;
        sunlight = Mathf.Lerp(0.1f, 1f, cycle);
    }

    void UpdateRain()
    {
        if (isRaining) 
        {
            rainTimer -= Time.deltaTime;
            if (rainTimer <= 0f)
            {
                isRaining = false;
                rainIntensity = 0f;
            }
        }
        else
        {
            float rainChance  = 0f;
            float minRainDuration = 0f;
            float maxRainDuration = 0f;

            if (season < 0.25f)
            {
                rainChance = 0.0005f;
                minRainDuration = 2f;
                maxRainDuration = 6f;
            } 
            else if (season < 0.5f)
            {
                rainChance = 0.001f;
                minRainDuration = 3f;
                maxRainDuration = 7f;
            }
            else if (season < 0.75f)
            {
                rainChance = 0.001f;
                minRainDuration = 3f;
                maxRainDuration = 7f;
            }
            else
            {
                rainChance = 0.0005f;
                minRainDuration = 2f;
                maxRainDuration = 5f;
            }

            if (Random.value < rainChance) 
            {
                isRaining = true;
                rainTimer = Random.Range(minRainDuration, maxRainDuration);
                rainIntensity = Random.Range(0.3f, 1f);
            }
        }

    }

    void UpdateBackground()
    {
        Color seasonColor = GetSeasonColor(season);

        currentBackgroundColor = Color.Lerp(currentBackgroundColor, seasonColor, Time.deltaTime * 2f);

        mainCamera.backgroundColor = currentBackgroundColor;
    }

    void UpdateRainOverlay()
    {
        if (rainOverlay == null) { return; }

        float targetDim = isRaining ? rainIntensity * maxRainDim : 0f;

        Color currentDim = rainOverlay.color;
        currentDim.a = Mathf.Lerp(currentDim.a, targetDim, Time.deltaTime * 2f);
        rainOverlay.color = currentDim;
    }

    Color GetSeasonColor(float currentSeason)
    {
        if (season < 0.25f)
        {
            // Winter -> Spring
            return Color.Lerp(winterColor, springColor, season / 0.25f);
        }
        else if (season < 0.5f)
        {
            // Spring -> Summer
            return Color.Lerp(springColor, summerColor, (season - 0.25f) / 0.25f);
        }
        else if (season < 0.75f)
        {
            // Summer -> Autumn
            return Color.Lerp(summerColor, autumnColor, (season - 0.5f) / 0.25f);
        }
        else
        {
            // Autumn -> Winter
            return Color.Lerp(autumnColor, winterColor, (season - 0.75f) / 0.25f);
        }
    }
}
