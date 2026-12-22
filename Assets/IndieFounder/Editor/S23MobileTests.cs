using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using IndieFounder.ThreeD.OS;
namespace IndieFounder.ThreeD.EditorTools {
 public class S23MobileTests {
  [Test] public void NotchBecomesSideInsets() {
   var i = MobileLayout.Compute(2796, 1290, new Rect(177, 63, 2442, 1227), 1602f); // iPhone Pro Max, landscape
   Assert.That(i.Left, Is.EqualTo(101.4f).Within(.5f)); Assert.That(i.Right, Is.EqualTo(i.Left).Within(.01f));
   Assert.That(i.Top, Is.EqualTo(0).Within(.01f)); Assert.That(i.Bottom, Is.EqualTo(MobileLayout.MaxVertical).Within(.01f));
  }
  [Test] public void NoNotchNoInsets() { var i = MobileLayout.Compute(1334, 750, new Rect(0, 0, 1334, 750), 1500f); Assert.AreEqual(0, i.Left + i.Right + i.Top + i.Bottom); }
  [Test] public void BadInputIsSafe() { var i = MobileLayout.Compute(0, 0, default, float.NaN); Assert.AreEqual(0, i.Left + i.Right + i.Top + i.Bottom); }
  [Test] public void OpensOnOlderIPhones() {
   Assert.AreEqual(BuildMobile.MinIOS, PlayerSettings.iOS.targetOSVersionString);
   Assert.That(System.Version.Parse(BuildMobile.MinIOS).Major, Is.LessThanOrEqualTo(16));
  }
 }
}