using UnityEngine;
using UnityEditor;
using TMPro;

public class TMP_TextRaycastDisablerEditor : EditorWindow
{
    [MenuItem("Tools/TMP Text Raycast Disabler")]
    public static void ShowWindow()
    {
        GetWindow<TMP_TextRaycastDisablerEditor>("TMP Text Raycast Disabler");
    }

    private void OnGUI()
    {
        GUILayout.Label("Disable RaycastTarget on TMP_Text", EditorStyles.boldLabel);

        if (GUILayout.Button("Disable RaycastTarget"))
        {
            DisableRaycastTargets();
        }
    }

    private void DisableRaycastTargets()
    {
        TMP_Text[] textComponents = FindObjectsOfType<TMP_Text>(true);
        
        foreach (TMP_Text text in textComponents)
        {
            text.raycastTarget = false;
        }

        Debug.Log("RaycastTarget has been set to false for all TMP_Text components in the scene: " + textComponents.Length);
    }
}
