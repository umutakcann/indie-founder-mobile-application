#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Finishes the exported Xcode project: every target opens on <see cref="BuildMobile.MinIOS"/>, and Info.plist says the game uses no non-exempt encryption (no question on each TestFlight upload).</summary>
 public static class IosPostBuild {
  [PostProcessBuild(100)]
  public static void Run(BuildTarget target, string path) {
   if (target != BuildTarget.iOS) return;
   var pp = PBXProject.GetPBXProjectPath(path); var p = new PBXProject(); p.ReadFromFile(pp);
   foreach (var g in new[] { p.ProjectGuid(), p.GetUnityMainTargetGuid(), p.GetUnityFrameworkTargetGuid() }) p.SetBuildProperty(g, "IPHONEOS_DEPLOYMENT_TARGET", BuildMobile.MinIOS);
   p.WriteToFile(pp);
   var ip = Path.Combine(path, "Info.plist"); var d = new PlistDocument(); d.ReadFromFile(ip); d.root.SetBoolean("ITSAppUsesNonExemptEncryption", false); d.WriteToFile(ip);
  }
 }
}
#endif