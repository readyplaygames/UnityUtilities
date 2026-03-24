using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class ReplaceEmptyImageSprites : EditorWindow {
	public Sprite replacement;

	[MenuItem("Tools/Replace Empty Images In Scene")]
	public static void ShowWindow() {
		GetWindow(typeof(ReplaceEmptyImageSprites));
	}

	void OnGUI() {
		replacement = (Sprite)EditorGUILayout.ObjectField(replacement, typeof(Sprite), false);
		if (GUILayout.Button("Replace All Empty Images in Scene") && replacement != null) {
			ReplaceEmptyWithNewSprite(FindObjectsOfType<Image>());
		}
	}
	private void ReplaceEmptyWithNewSprite(Image[] images) {
		Undo.IncrementCurrentGroup();
		Undo.SetCurrentGroupName("Replace Empty Sprites");
		int undoGroup = Undo.GetCurrentGroup();
		foreach (Image img in images) {
			if (img.sprite == null) {
				Undo.RecordObject(img, "Replace Empty Sprites");
				img.sprite = replacement;
			}
		}
		Undo.CollapseUndoOperations(undoGroup);

		Undo.IncrementCurrentGroup();
		Undo.SetCurrentGroupName("Preserve Aspect Unchecked For Background Images");
		undoGroup = Undo.GetCurrentGroup();
		foreach (Image img in images) {
			if (img.sprite == replacement) {
				Undo.RecordObject(img, "Preserve Aspect Unchecked For Background Images");
				img.preserveAspect = false;
			}
		}
		Undo.CollapseUndoOperations(undoGroup);	
	}
}


