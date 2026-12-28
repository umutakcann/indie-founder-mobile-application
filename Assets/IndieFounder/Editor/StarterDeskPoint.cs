using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>S26: adds the scene point the free starter desk is read from, at the place the code used so far. Move, turn or scale it like any object.</summary>
 public static class StarterDeskPoint {
  [MenuItem("Indie Founder 3D/Add Starter Desk Point")]
  public static void Run() {
   if (Application.isPlaying) { EditorUtility.DisplayDialog("Starter Desk Point", "Önce Play'den çık; Play sırasında eklenen nokta kaybolur.", "OK"); return; }
   var office = Object.FindFirstObjectByType<OfficeRoot>();
   if (office == null) { EditorUtility.DisplayDialog("Starter Desk Point", "Sahnede Office (OfficeRoot) yok. Önce S05 sahnesini aç.", "OK"); return; }
   if (office.starterDesk == null) {
    var go = new GameObject("Starter Desk Point"); Undo.RegisterCreatedObjectUndo(go, "Starter Desk Point"); go.transform.SetParent(office.transform, true);
    go.transform.position = new Vector3(-2.5f, 0, -2.25f); go.transform.rotation = Quaternion.Euler(0, 270, 0);
    Undo.RecordObject(office, "Starter Desk Point"); office.starterDesk = go.transform; EditorUtility.SetDirty(office); PrefabUtility.RecordPrefabInstancePropertyModifications(office); EditorSceneManager.MarkSceneDirty(office.gameObject.scene);
   }
   Selection.activeObject = office.starterDesk.gameObject; SceneView.FrameLastActiveSceneView();
  }
 }
}
