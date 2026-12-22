using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>Phones and tablets: keeps the HUD, windows and Room Builder clear of the notch / Dynamic Island and the home indicator,
 /// and switches on the bigger touch targets (USS class "os-mobile"). Backgrounds stay full screen. Does nothing on desktop.</summary>
 public sealed class MobileLayout {
  /// <summary>Edge distances in panel units.</summary>
  public struct Insets { public float Left, Right, Top, Bottom; }
  /// <summary>The home indicator is a thin line: a small gap clears it, and the full inset would push the dock into the left column.</summary>
  public const float MaxVertical = 8f;
  /// <summary>Editor captures and tests: pretend to be this device (screen pixels + safe area). Null on a real device.</summary>
  public static (int w, int h, Rect safe)? Simulate;
  public static bool Active => Simulate.HasValue || Application.isMobilePlatform;

  readonly VisualElement root; float next; bool classOn;
  public MobileLayout(VisualElement root) { this.root = root; }

  /// <summary>Safe area (pixels, origin bottom-left) to panel units.</summary>
  public static Insets Compute(int w, int h, Rect safe, float panelWidth) {
   if (w <= 0 || h <= 0 || float.IsNaN(panelWidth) || panelWidth <= 0 || safe.width <= 0) return default;
   float k = panelWidth / w;
   return new Insets {
    Left = Mathf.Max(0, safe.xMin) * k, Right = Mathf.Max(0, w - safe.xMax) * k,
    Top = Mathf.Min(MaxVertical, Mathf.Max(0, h - safe.yMax) * k), Bottom = Mathf.Min(MaxVertical, Mathf.Max(0, safe.yMin) * k)
   };
  }

  /// <summary>Called every frame; re-applies a few times a second because the title, intro and builder create their elements later (and the phone can be turned round).</summary>
  public void Live() {
   if (!Active) return;
   if (!classOn) { root.AddToClassList("os-mobile"); classOn = true; }
   if (Time.unscaledTime < next) return; next = Time.unscaledTime + .2f;
   var d = Simulate ?? (Screen.width, Screen.height, Screen.safeArea);
   var i = Compute(d.w, d.h, d.safe, root.resolvedStyle.width);
   All("hud", i, true, true, true, true); All("os-desktop", i, true, true, true, true); All("rb", i, true, true, true, true);
   All("toasts", i, true, false, true, false);
   All("title-sound", i, false, true, true, false); All("title-ver", i, false, true, false, true); All("title-rights", i, true, false, false, true);
   All("intro-stage", i, true, true, false, false);
   root.Query(className: "intro-box").ForEach(e => { e.style.marginLeft = Mathf.Max(60, i.Left + 16); e.style.marginRight = Mathf.Max(60, i.Right + 16); });
  }
  void All(string cls, Insets i, bool l, bool r, bool t, bool b) => root.Query(className: cls).ForEach(e => {
   if (l) e.style.marginLeft = i.Left; if (r) e.style.marginRight = i.Right; if (t) e.style.marginTop = i.Top; if (b) e.style.marginBottom = i.Bottom;
  });
 }
}