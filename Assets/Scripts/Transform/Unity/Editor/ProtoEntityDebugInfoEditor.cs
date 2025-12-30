using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Asteroids.Transform.Unity.Editor
{
    [CustomEditor(typeof(ProtoEntityDebugInfo))]
    public class ProtoEntityDebugInfoEditor : UnityEditor.Editor
    {
        private Dictionary<string, bool> _componentFoldouts = new();
        private Vector2 _scrollPosition;

        public override void OnInspectorGUI()
        {
            ProtoEntityDebugInfo debugInfo = (ProtoEntityDebugInfo)target;

            // Scroll view for potentially many components
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            // Basic info
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.IntField("Entity ID", debugInfo.EntityId);
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndVertical();

            // Components
            List<DebugComponentData> components = debugInfo.Components;

            if (components.Count == 0)
            {
                EditorGUILayout.HelpBox("No components found", MessageType.Info);
                EditorGUILayout.EndScrollView();
                return;
            }

            // Display each component
            for (int componentIndex = 0; componentIndex < components.Count; componentIndex++)
            {
                var component = components[componentIndex];

                // Component header
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                {
                    EditorGUI.indentLevel++;

                    // Component foldout with name and field count
                    string componentHeader = component.ComponentName;

                    bool foldout = _componentFoldouts.TryGetValue(component.ComponentName, out bool value) && value;
                    _componentFoldouts[component.ComponentName] = EditorGUILayout.Foldout(
                        foldout,
                        componentHeader,
                        true,
                        EditorStyles.foldoutHeader
                    );

                    if (_componentFoldouts[component.ComponentName])
                    {
                        EditorGUI.indentLevel++;

                        // Display fields
                        foreach (DebugFieldData field in component.Fields)
                        {
                            DrawFieldValue(field, field.FieldName);
                        }

                        EditorGUI.indentLevel--;
                    }

                    EditorGUI.indentLevel--;
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(5);
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawFieldValue(DebugFieldData field, string fieldName)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(fieldName, GUILayout.Width(EditorGUIUtility.labelWidth));
            EditorGUI.BeginDisabledGroup(true);

            switch (field.Type)
            {
                case DebugFieldType.Int:
                    EditorGUILayout.IntField(field.IntValue, GUILayout.ExpandWidth(true));
                    break;

                case DebugFieldType.Float:
                    EditorGUILayout.FloatField(field.FloatValue, GUILayout.ExpandWidth(true));
                    break;

                case DebugFieldType.String:
                    EditorGUILayout.TextField(field.StringValue, GUILayout.ExpandWidth(true));
                    break;

                case DebugFieldType.Bool:
                    EditorGUILayout.Toggle(field.BoolValue, GUILayout.ExpandWidth(true));
                    break;

                case DebugFieldType.Entity:
                    EditorGUILayout.IntField(field.EntityIdValue, GUILayout.ExpandWidth(true));
                    break;

                case DebugFieldType.UnityObject:
                    EditorGUILayout.ObjectField(field.ObjectValue, field.ObjectValue.GetType(), true, GUILayout.ExpandWidth(true));
                    break;

                case DebugFieldType.Position:
                    EditorGUILayout.Vector2Field(string.Empty, field.PositionValue, GUILayout.ExpandWidth(true));
                    break;
            }

            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();
        }
    }
}