using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class AutoSave : EditorWindow
{
    public bool isAutoSaving = true;
    public int saveTime = 300;
    public double nextSave = 0;
    [MenuItem("Tools/Auto Save")]
    static void Init()
    {
        AutoSave window = (AutoSave)EditorWindow.GetWindow(typeof(AutoSave));
        window.Show();
    }

    void OnGUI()
    {
        isAutoSaving = EditorGUILayout.Toggle("Auto Save", isAutoSaving);
		
		if(isAutoSaving)
        {
			saveTime = EditorGUILayout.IntField("Save Every (sec)", saveTime);
			double timeToSave = nextSave - EditorApplication.timeSinceStartup;
			EditorGUILayout.LabelField("Next Save:", Mathf.RoundToInt((float)timeToSave).ToString("D") + " Sec");        

			Repaint();
			if (EditorApplication.timeSinceStartup > nextSave)
			{       
				Save();
			}
		}
		if(GUILayout.Button("Save"))
        {
            Save();
        }
    }
    private void Save()
    {
        if(!Application.isPlaying)
        {
            Scene scene = EditorSceneManager.GetActiveScene();
            string path = scene.path;
            bool saveOK = EditorSceneManager.SaveScene(scene,path);
            nextSave = EditorApplication.timeSinceStartup + saveTime;
        }
    }
}