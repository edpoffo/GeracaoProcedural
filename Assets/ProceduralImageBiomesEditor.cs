#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ProceduralImageBiomes))]
public class ProceduralImageBiomesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw default inspector first
        DrawDefaultInspector();

        // Get reference to the actual target
        var generator = (ProceduralImageBiomes)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Map Generation Tools", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Mostrar mapa de altura"))
        {
            generator.HeightMap();
        }
        
        if (GUILayout.Button("Mostrar mapa de vegetação"))
        {
            generator.VegetationMap();
        }
        
        if (GUILayout.Button("Mostrar mapa de montanha"))
        {
            generator.MountainMap();
        }
        
        if (GUILayout.Button("Gerar mapa completo"))
        {
            generator.GenerateMap();
        }
    }
}
#endif