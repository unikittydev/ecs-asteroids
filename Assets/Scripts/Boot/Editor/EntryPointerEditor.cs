using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.LowLevel;

namespace Asteroids.Boot.Editor
{
    [CustomEditor(typeof(EntryPoint))]
    public class EntryPointerEditor : UnityEditor.Editor
    {
        private StringBuilder _sb = new();

        public override void OnInspectorGUI()
        {
            _sb.Clear();
            RecursivePlayerLoopPrint(PlayerLoop.GetCurrentPlayerLoop(), _sb, 0);
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextArea(_sb.ToString(), GUILayout.ExpandHeight(true));
            EditorGUI.EndDisabledGroup();
        }

        private static void RecursivePlayerLoopPrint(PlayerLoopSystem playerLoopSystem, StringBuilder sb, int depth)
        {
            if (depth == 0)
            {
                sb.AppendLine("ROOT NODE");
            }
            else if (playerLoopSystem.type != null)
            {
                for (int i = 0; i < depth; i++)
                {
                    sb.Append("\t");
                }
                sb.AppendLine(playerLoopSystem.type.Name);
            }
            if (playerLoopSystem.subSystemList != null)
            {
                depth++;
                foreach (var s in playerLoopSystem.subSystemList)
                {
                    RecursivePlayerLoopPrint(s, sb, depth);
                }
                depth--;
            }
        }
    }
}