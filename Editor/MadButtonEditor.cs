#if UNITY_EDITOR
using SWP.MadUI;
using UnityEditor;

[CustomEditor(typeof(MadButton)), CanEditMultipleObjects]
public class MadButtonEditor : UnityEditor.UI.ButtonEditor
{
    private SerializedProperty assignedGamepadInput;
    private SerializedProperty buttonStyle;
    private SerializedProperty fill;
    private SerializedProperty speed;
    private SerializedProperty effectIndex;
    private SerializedProperty useAudio;

    protected override void OnEnable()
    {
        base.OnEnable();
        assignedGamepadInput = serializedObject.FindProperty(nameof(assignedGamepadInput));
        buttonStyle = serializedObject.FindProperty(nameof(buttonStyle));
        fill = serializedObject.FindProperty(nameof(fill));
        speed = serializedObject.FindProperty(nameof(speed));
        effectIndex = serializedObject.FindProperty(nameof(effectIndex));
        useAudio = serializedObject.FindProperty(nameof(useAudio));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(assignedGamepadInput);
        EditorGUILayout.PropertyField(buttonStyle);

        switch ((MadButton.ButtonStyle)buttonStyle.boxedValue)
        {
            case MadButton.ButtonStyle.Normal:
            case MadButton.ButtonStyle.Rapid:
                break;
            case MadButton.ButtonStyle.Fill:
                EditorGUILayout.PropertyField(fill);
                EditorGUILayout.PropertyField(speed);
                break;
        }
        EditorGUILayout.PropertyField(effectIndex);
        EditorGUILayout.PropertyField(useAudio);

        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }
}
#endif
