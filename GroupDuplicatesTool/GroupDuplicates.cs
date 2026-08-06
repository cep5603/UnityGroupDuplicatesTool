using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

namespace GroupDuplicatesTool
{
    /// <summary>
    /// Provides functionality to find and group duplicate root GameObjects in the hierarchy.
    /// </summary>
    public static class GroupDuplicates
    {
        private const string ConsolePrefKey = "GroupDuplicatesTool.ShowConsoleMessage";
        private const string DialogPrefKey = "GroupDuplicatesTool.ShowDialogMessage";

        /// <summary>
        /// When true, prints to the console after grouping.
        /// </summary>
        public static bool ShowConsoleMessage { get; private set; } = true;

        /// <summary>
        /// When true, shows an EditorUtility dialog after grouping.
        /// </summary>
        public static bool ShowDialogMessage { get; private set; } = false;

        private static readonly Regex duplicateSuffix = new(@"\s+\(\d+\)$", RegexOptions.Compiled);

        static GroupDuplicates()
        {
            ShowConsoleMessage = EditorPrefs.GetBool(ConsolePrefKey, ShowConsoleMessage);
            ShowDialogMessage = EditorPrefs.GetBool(DialogPrefKey, ShowDialogMessage);
        }

        /// <summary>
        /// Finds duplicate root GameObjects with identical base names and groups them under a new parent GameObject named "Group - {BaseName}".
        /// </summary>
        public static void GroupDuplicateRootGameObjects()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Group Duplicates can only be used in Edit Mode.");
                return;
            }

            Scene activeScene = SceneManager.GetActiveScene();
            GameObject[] sceneRoots = activeScene.GetRootGameObjects();

            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Group Duplicates");

            Dictionary<string, List<GameObject>> rootGameObjects = new();

            foreach (GameObject go in sceneRoots)
            {
                if (go == null)
                    continue;

                string baseName = GetBaseName(go.name);
                rootGameObjects.TryAdd(baseName, new List<GameObject>());
                rootGameObjects[baseName].Add(go);
            }

            int groupedCount = 0;

            foreach (KeyValuePair<string, List<GameObject>> goPair in rootGameObjects)
            {
                string groupName = $"Group - {goPair.Key}";
                GameObject groupObject = FindRootGameObjectByName(sceneRoots, groupName);

                // Create a new groupObject if there are root duplicates and no present groupObject
                if (groupObject == null && goPair.Value.Count > 1)
                {
                    groupObject = new GameObject(groupName);
                    Undo.RegisterCreatedObjectUndo(groupObject, "Group Duplicates");

                    // Keep group in same place where first duplicate was
                    int firstIndex = goPair.Value.Min(o => o.transform.GetSiblingIndex());
                    groupObject.transform.SetSiblingIndex(firstIndex);
                }

                if (groupObject == null)
                    continue;

                // Move all root duplicates to group (roots top -> bottom so children keep original order; undo restores correctly still)
                foreach (GameObject obj in goPair.Value.OrderBy(o => o.transform.GetSiblingIndex()))
                {
                    if (obj == null || obj.transform.parent == groupObject.transform)
                        continue;

                    Undo.RegisterCompleteObjectUndo(obj.transform, "Group Duplicates");
                    Undo.SetTransformParent(obj.transform, groupObject.transform, "Group Duplicates");

                    groupedCount++;
                }
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorApplication.RepaintHierarchyWindow();

            if (ShowConsoleMessage)
                Debug.Log($"Grouped {groupedCount} GameObject{(groupedCount == 1 ? "" : "s")}");
            if (ShowDialogMessage)
                EditorUtility.DisplayDialog("Group Duplicates", $"Grouped {groupedCount} GameObject{(groupedCount == 1 ? "" : "s")}.", "OK");
        }

        /// <summary>
        /// Strips auto-generated numerical suffixes from GameObject names.
        /// </summary>
        private static string GetBaseName(string name) => string.IsNullOrEmpty(name) ? name : duplicateSuffix.Replace(name, string.Empty);

        private static GameObject FindRootGameObjectByName(IEnumerable<GameObject> rootGameObjects, string name)
        {
            return rootGameObjects.FirstOrDefault(go => go != null && go.name == name);
        }

        /// <summary>
        /// Saves the values of <paramref name="showConsole"/> and <paramref name="showDialog"/> to <see cref="EditorPrefs"/>.
        /// </summary>
        public static void SetMessagePreferences(bool showConsole, bool showDialog)
        {
            if (ShowConsoleMessage != showConsole)
            {
                ShowConsoleMessage = showConsole;
                EditorPrefs.SetBool(ConsolePrefKey, showConsole);
            }

            if (ShowDialogMessage != showDialog)
            {
                ShowDialogMessage = showDialog;
                EditorPrefs.SetBool(DialogPrefKey, showDialog);
            }
        }
    }
}
