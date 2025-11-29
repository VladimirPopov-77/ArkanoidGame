using MapComponents;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;


public class MapGenerator : MonoBehaviour
{
    [SerializeField] private GameObject mapParent;
    [SerializeField] private mapComponentPrefab[] mapComponentPrefabs;
    [SerializeField] private bool isGenerationRandom;
    public Map MapForGeneration;
    
    private GridLayoutGroup mapGridLayout;
    private int mapHeight = 8;
    private int mapLength = 6;

    private void Awake()
    {
        mapGridLayout = mapParent.GetComponent<GridLayoutGroup>();
        Generate(MapForGeneration, isGenerationRandom);
    }
    public void Generate(Map map, bool isGenerationRandom)
    {
        if (isGenerationRandom)
            RandomGeneration();
        else
        {
            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapLength; x++)
                {
                    Debug.Log(MapForGeneration);
                    try
                    {
                        mapComponentPrefab mapComponent = mapComponentPrefabs.First(mc => mc.mapComponent == map.MapGrid[x + y * 6]);
                        GameObject mc = Instantiate(mapComponent.gameObject, mapParent.transform);
                    }
                    catch(Exception ex)
                    {
                        Debug.LogError($"Не удалось сгенерировать элемент карты: {ex}");
                    }
                }
            }
        }
    }
     
    private void RandomGeneration()
    {
        int brickQuantity = 0;
        Map.MapComponent[] mapGrid = new Map.MapComponent[mapHeight * mapLength];
        for(int x = 0; x < mapLength; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                if ((x - 1 + y * 6 >= 0 && mapGrid[x - 1 + y * 6] == Map.MapComponent.Wall) && (x + (y - 1) * 6 >= 0 && mapGrid[x + (y - 1) * 6] == Map.MapComponent.Wall) && (x + (y + 1) * 6 >= 0 && x + (y + 1) * 6 < mapGrid.Length && mapGrid[x + (y + 1) * 6] == Map.MapComponent.Wall))
                    mapGrid[x + y * 6] = (Map.MapComponent)(UnityEngine.Random.Range(1, 4) == 1 ? 0 : UnityEngine.Random.Range(2, 4));
                else
                    mapGrid[x + y * 6] = (Map.MapComponent)(UnityEngine.Random.Range(0, 4));
                if (mapGrid[x + y * 6] == Map.MapComponent.Brick || mapGrid[x + y * 6] == Map.MapComponent.BonusBrick)
                    brickQuantity++;
            }
        }
        MapForGeneration = new Map(mapGrid, brickQuantity);
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapLength; x++)
            {
                try
                {
                    mapComponentPrefab mapComponent = mapComponentPrefabs.First(mc => mc.mapComponent == MapForGeneration.MapGrid[x + y * 6]);
                    GameObject mc = Instantiate(mapComponent.gameObject, mapParent.transform);

                }
                catch (Exception ex)
                {
                    Debug.LogError($"Не удалось сгенерировать элемент карты: {ex}");
                }
            }
        }

    }

    [Serializable]
    private struct mapComponentPrefab
    {
        public GameObject gameObject;
        public Map.MapComponent mapComponent;
    }
}
