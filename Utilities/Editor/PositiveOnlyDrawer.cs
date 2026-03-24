using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(PositiveOnlyAttribute))]
public sealed class PositiveOnlyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType == SerializedPropertyType.Float)
        {
            EditorGUI.BeginProperty(position, label, property);

            float value = EditorGUI.FloatField(position, label, property.floatValue);

            if (value < 0f)
            {
                value = 0f;
            }

            property.floatValue = value;

            EditorGUI.EndProperty();
        }
        else
        {
            EditorGUI.LabelField(position, label.text, "Use PositiveOnly with float.");
        }
    }
}