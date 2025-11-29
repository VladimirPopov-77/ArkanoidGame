using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MapComponents
{

    [CreateAssetMenu(fileName = "New Map", menuName = "Карта")]
    public class Map : ScriptableObject
    {
        public MapComponent[] MapGrid
        {
            get;
            private set;
        }
        public int BricksQuantity
        {
            get;
            private set;
        }

        /// <summary>
        /// Обновление размера массива mapGrid
        /// </summary>
        /// <param name="width">Количество строк в новом массиве</param>
        /// <param name="height">Количество столбцов в новом массиве</param>
        public void SetNewResolution(int width, int height)
        {
            try
            {
                MapComponent[] temp_MapGrid = new MapComponent[width*height];
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        temp_MapGrid[x + y * 6] =  MapComponent.Space;
                    }
                }
                MapGrid = temp_MapGrid;
                SaveMap();
            }
            catch(Exception ex)
            {
                Debug.LogError($"Ошибка при обновлении размера карты {ex}");
            }
        }
        public Map(MapComponent[] mapComponents, int bricksNum)
        {
            MapGrid = mapComponents;
            BricksQuantity = bricksNum;
        }

        public void SetBricksQuantity()
        {
            BricksQuantity = 0;
            foreach (MapComponent mc in MapGrid)
            {
                if (mc == MapComponent.Brick || mc == MapComponent.BonusBrick)
                    BricksQuantity++;
            }
        }

        public void SaveMap()
        {
            string saveLog = "";
            foreach(MapComponent mc in MapGrid)
            {
                saveLog += ((int)mc).ToString() + " ";
            }
            PlayerPrefs.SetString("Map", saveLog);
        }

        public void LoadMap()
        {
            string loadLog = PlayerPrefs.GetString("Map", String.Empty);
            if(loadLog != String.Empty)
            {
                MapGrid = new MapComponent[loadLog.Split().Length];
                for(int i = 0;  i < loadLog.Trim().Split().Length; i++)
                {
                    MapGrid[i] = (MapComponent)Convert.ToInt32(loadLog.Trim().Split()[i]);
                }
            }
        }

        /// <summary>
        /// База объектов, допустимых на карте
        /// </summary> 
        public enum MapComponent 
        { 
            Space, 
            Wall, 
            Brick,
            BonusBrick
        };
    }
}