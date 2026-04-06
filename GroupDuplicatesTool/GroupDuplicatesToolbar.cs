using UnityEngine;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;

namespace GroupDuplicatesTool
{
    /// <summary>
    /// Scene View toolbar for the tool.
    /// </summary>
    [Overlay(typeof(SceneView), "Group Duplicate Root Objects")]
    public class GroupDuplicatesToolbar : ToolbarOverlay, ITransientOverlay
    {
        public GroupDuplicatesToolbar() : base(GroupDuplicatesButton.ID)
        {

        }

        // This line hides the toolbar button while play mode is active to clear up room on the toolbar
        public bool visible => !EditorApplication.isPlaying;

        [EditorToolbarElement(ID)]
        private class GroupDuplicatesButton : EditorToolbarButton
        {
            public const string ID = "GroupDuplicates/GroupDuplicatesButton";

            public GroupDuplicatesButton()
            {
                text = "Group Duplicates";
                icon = EditorGUIUtility.IconContent("d_FilterByType").image as Texture2D;
                //icon = EditorGUIUtility.IconContent("d_Folder Icon").image as Texture2D;
                //icon = EditorGUIUtility.IconContent("GameObject On Icon").image as Texture2D;
                tooltip = "Group duplicate root GameObjects in the Hierarchy.";
                clicked += GroupDuplicates.GroupDuplicateRootGameObjects;
            }
        }
    }
}
