using UnityEditor;
using UnityEngine;
public class RectTransformUtilities 
{
    [MenuItem("CONTEXT/RectTransform/Zero Out")]
    static void ZeroOut(MenuCommand command)
    {
		Undo.RecordObject(command.context, "Zero Offsets");
        RectTransform body = (RectTransform)command.context;
        body.offsetMin = 
        body.offsetMax = new Vector2(0, 0);
    }
}