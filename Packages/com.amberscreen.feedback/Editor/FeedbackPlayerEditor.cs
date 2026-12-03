using System;
using UnityEditor;
using UnityEngine;

namespace AmberScreen.Feedback.Editor
{
    [CustomEditor(typeof(FeedbackPlayer))]
    sealed class FeedbackPlayerEditor : UnityEditor.Editor
    {
        static readonly (Type type, string label)[] s_Types =
        {
            (typeof(CameraShakeFeedback), "Camera shake"),
            (typeof(HitStopFeedback), "Hit-stop"),
            (typeof(TimeScaleRampFeedback), "Time-scale ramp"),
            (typeof(RumbleFeedback), "Rumble"),
            (typeof(PunchFeedback), "Punch"),
            (typeof(SquashStretchFeedback), "Squash and stretch"),
            (typeof(TextPopFeedback), "Text pop"),
            (typeof(ScreenFlashFeedback), "Screen flash"),
            (typeof(AudioOneShotFeedback), "Audio one-shot")
        };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("intensity"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("initialDelay"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("cooldown"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("chance"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("durationMultiplier"));

            var list = serializedObject.FindProperty("feedbacks");
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Feedbacks", EditorStyles.boldLabel);
            for (int i = 0; i < list.arraySize; i++)
            {
                var entry = list.GetArrayElementAtIndex(i);
                bool moved = false;
                EditorGUILayout.BeginHorizontal();
                if (entry.managedReferenceValue == null)
                {
                    EditorGUILayout.LabelField("Missing entry");
                }
                else
                {
                    var enabled = entry.FindPropertyRelative("enabled");
                    var label = entry.FindPropertyRelative("label");
                    enabled.boolValue = EditorGUILayout.Toggle(enabled.boolValue, GUILayout.Width(16f));
                    label.stringValue = EditorGUILayout.TextField(label.stringValue);
                }

                using (new EditorGUI.DisabledScope(i == 0))
                {
                    if (GUILayout.Button("Up", GUILayout.Width(40f)))
                    {
                        list.MoveArrayElement(i, i - 1);
                        moved = true;
                    }
                }

                using (new EditorGUI.DisabledScope(i == list.arraySize - 1))
                {
                    if (GUILayout.Button("Down", GUILayout.Width(52f)))
                    {
                        list.MoveArrayElement(i, i + 1);
                        moved = true;
                    }
                }

                if (GUILayout.Button("Remove", GUILayout.Width(64f)))
                {
                    list.DeleteArrayElementAtIndex(i);
                    moved = true;
                }

                EditorGUILayout.EndHorizontal();
                if (moved)
                    break;
                if (entry.managedReferenceValue != null)
                    EditorGUILayout.PropertyField(entry, new GUIContent(entry.managedReferenceValue.GetType().Name), true);
            }

            if (GUILayout.Button("Add Feedback"))
            {
                var menu = new GenericMenu();
                for (int i = 0; i < s_Types.Length; i++)
                {
                    var pair = s_Types[i];
                    menu.AddItem(new GUIContent(pair.label), false, () => Add(pair.type, pair.label));
                }

                menu.ShowAsContext();
            }

            serializedObject.ApplyModifiedProperties();

            if (Application.isPlaying && GUILayout.Button("Preview"))
                ((FeedbackPlayer)target).Play();
        }

        void Add(Type type, string label)
        {
            serializedObject.Update();
            var list = serializedObject.FindProperty("feedbacks");
            int index = list.arraySize;
            list.InsertArrayElementAtIndex(index);
            var entry = list.GetArrayElementAtIndex(index);
            var created = (Feedback)Activator.CreateInstance(type);
            created.label = label;
            entry.managedReferenceValue = created;
            serializedObject.ApplyModifiedProperties();
        }
    }
}
