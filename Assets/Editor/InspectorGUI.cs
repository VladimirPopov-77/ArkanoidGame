using MapComponents;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Map)), CanEditMultipleObjects]
public class MapEditor : Editor
{
    private Map map;

    private void OnEnable()
    {
        map ??= (Map)target;

        map.LoadMap();
        map.SetBricksQuantity();

        if (map.MapGrid == null)
            map.SetNewResolution(6,8);
    }

    public override void OnInspectorGUI()
    {
        GUILayout.Label("Карта", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 16 });

        GenerateMap();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(map);
            map.SaveMap();
            map.SetBricksQuantity();
        }
    }

    /// <summary>
    /// Метод, отвечающий за отрисовку карты в меню инспектора
    /// </summary>
    private void GenerateMap()
    {
        GUILayout.Space(20);

        GUILayout.Label("Макет карты:", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Italic, fontSize = 12 });

        GUILayout.Space(20);
        Color originalColor = GUI.backgroundColor;
        for (int y = 0; y < map.MapGrid.Length / 6; y++)
        {
            GUILayout.BeginHorizontal();
            {
                for (int x = 0; x < map.MapGrid.Length / 8; x++)
                {
                    int posX = x;
                    int posY = y;
                    GUI.backgroundColor = ColorFromMapComponent(map.MapGrid[posX + posY * 6]);
                    GUILayout.FlexibleSpace();
                    map.MapGrid[posX + posY * 6] = (Map.MapComponent)EditorGUILayout.EnumPopup(map.MapGrid[posX + posY * 6]);
                    GUILayout.FlexibleSpace();
                    GUI.backgroundColor = originalColor;
                }
            }
            GUILayout.EndHorizontal();
        }

        GUILayout.Space(200);

        GUILayout.BeginHorizontal();
        {
            GUI.backgroundColor = Color.red;
            GUILayout.FlexibleSpace();
            GUILayout.Box("", new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fixedWidth = 100});
            GUILayout.FlexibleSpace();
            GUI.backgroundColor = originalColor;
        }
        GUILayout.EndHorizontal();
    }
    private Color ColorFromMapComponent(Map.MapComponent mapComponent)
    {
        switch (mapComponent)
        {
            case Map.MapComponent.Space:
                return Color.cyan;
            case Map.MapComponent.Brick:
                return Color.green;
            case Map.MapComponent.BonusBrick:
                return Color.yellow;
            case Map.MapComponent.Wall:
                return Color.black;
            default:
                return Color.gray;
        }
    }
}