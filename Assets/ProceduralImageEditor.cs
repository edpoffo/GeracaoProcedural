#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ProceduralImage))]
public class ProceduralImageEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw default inspector first
        DrawDefaultInspector();

        // Get reference to the actual target
        var generator = (ProceduralImage)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Map Generation Tools", EditorStyles.boldLabel);

        if (GUILayout.Button("Gerar com valores aleatórios"))
        {
            generator.GenerateRandomImage(); // Call your public method
        }
        if (GUILayout.Button("Gerar com perlin"))
        {
            generator.GenerateRandomPerlinImage(); // Call your public method
        }
    }
}
#endif