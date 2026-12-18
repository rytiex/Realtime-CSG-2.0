using System.Collections.Generic;
using InternalRealtimeCSG;
using RealtimeCSG.Components;
using UnityEditor;
using UnityEngine;

namespace RealtimeCSG
{
    internal static class SnapSelectionToGridUtility
    {
        private const string EDIT_MENU_PATH = "Edit/Realtime-CSG/Snap Selected To Grid";
        private const string HIERARCHY_MENU_PATH = "GameObject/Realtime-CSG/Snap To Grid";

        [MenuItem(EDIT_MENU_PATH, true)]
        [MenuItem(HIERARCHY_MENU_PATH, true, 33)]
        private static bool ValidateSnapSelection()
        {
            return Selection.transforms.Length > 0;
        }

        [MenuItem(EDIT_MENU_PATH)]
        [MenuItem(HIERARCHY_MENU_PATH, false, 33)]
        [MenuItem("CONTEXT/CSGBrush/Snap To Grid")]
        [MenuItem("CONTEXT/CSGOperation/Snap To Grid")]
        [MenuItem("CONTEXT/CSGModel/Snap To Grid")]
        private static void SnapSelection()
        {
            SceneView sceneView = SceneView.lastActiveSceneView;

            if(sceneView == null || sceneView.camera == null)
            {
                Debug.LogWarning("Realtime-CSG: open a Scene view to snap to grid");
                return;
            }

            List<CSGBrush> brushes = new List<CSGBrush>();

            foreach(Transform transform in Selection.GetTransforms(SelectionMode.Editable | SelectionMode.Deep))
            {
                if(transform.TryGetComponent(out CSGBrush brush))
                {
                    brushes.Add(brush);
                }
            }

            if(brushes.Count == 0)
            {
                return;
            }

            Undo.IncrementCurrentGroup();
            int groupIndex = Undo.GetCurrentGroup();

            foreach(CSGBrush brush in brushes)
            {
                Undo.RecordObject(brush.transform, "Snap brushes to grid");
                BrushOperations.SnapToGrid(sceneView.camera, new[] { brush });
            }

            Undo.CollapseUndoOperations(groupIndex);
            Debug.Log("Realtime-CSG: snapped " + brushes.Count + " brushes to grid");
        }
    }
}
