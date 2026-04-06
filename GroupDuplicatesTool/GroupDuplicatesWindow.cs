using UnityEngine;
using UnityEditor;

namespace GroupDuplicatesTool
{
    /// <summary>
    /// Editor window for the tool.
    /// </summary>
    public class GroupDuplicatesWindow : EditorWindow
    {
        [MenuItem("Tools/Group Duplicate Root Objects")]
        public static void ShowWindow()
        {
            GetWindow<GroupDuplicatesWindow>("Group Duplicate Root Objects");
        }

        private void OnGUI()
        {
            GUILayout.Space(10f);

            EditorGUI.BeginDisabledGroup(EditorApplication.isPlayingOrWillChangePlaymode);
            if (GUILayout.Button("Group Duplicate Root Objects", GUILayout.Height(30)))
                GroupDuplicates.GroupDuplicateRootGameObjects();
            EditorGUI.EndDisabledGroup();

            GUILayout.Space(5f);
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            GUILayout.Space(5f);

            bool showConsole = EditorGUILayout.ToggleLeft("Show result in console", GroupDuplicates.ShowConsoleMessage);
            bool showDialog = EditorGUILayout.ToggleLeft("Show result in dialog", GroupDuplicates.ShowDialogMessage);

            if (showConsole != GroupDuplicates.ShowConsoleMessage || showDialog != GroupDuplicates.ShowDialogMessage)
                GroupDuplicates.SetMessagePreferences(showConsole, showDialog);
        }
    }
}
