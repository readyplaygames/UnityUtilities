using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class EditorOnlyTagDetector
{
    [MenuItem("Tools/Detect EditorOnly Objects")]
    private static void Detect()
    {
        GameObject[] allObjects = Object.FindObjectsOfType<GameObject>(true);
        List<GameObject> editorOnlyObjects = new List<GameObject>();

        for (int i = 0; i < allObjects.Length; i++)
        {
            if (allObjects[i].CompareTag("EditorOnly"))
            {
                editorOnlyObjects.Add(allObjects[i]);
            }
        }

        Selection.objects = editorOnlyObjects.ToArray();
    }
}
