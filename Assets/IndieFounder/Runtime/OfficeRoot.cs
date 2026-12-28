using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>Marks the office room that lives in the scene (editable in the Scene view). Foundation uses it instead of building the room in code.
 /// The settings below let the hand-made scene be the boss: what you delete in the Scene does not come back in Play.</summary>
 public class OfficeRoot : MonoBehaviour {
  [Header("Sahne = oyun")]
  [Tooltip("ON: Play'e basinca sahneye kodla HICBIR esya, masa veya karakter eklenmez; oyun Scene'de ne goruyorsan onu gosterir.")]
  public bool sceneIsFinal = true;
  [Tooltip("Kamera acisi (derece). -45 = sag tarafa bakis, 45 = sol tarafa bakis.")]
  public float cameraYaw = -45f;
  [Tooltip("Oyuncunun ana karakteri (bos birakilirsa sahnedeki animasyonlu karakter otomatik bulunur).")]
  public Transform mainCharacter;
  [Header("Sahne tasarimi (Scene design)")]
  [Tooltip("ON: oyunun baslangic mobilyalari (kanepe, sehpa, kitaplik, bitki) kayittan silinir; senin sahnede koydugun esyalar kullanilir.")]
  public bool removeStarterFurniture = true;
  [Tooltip("ON: calisan masasi kodla olusturulur. OFF: sahnedeki kendi masani kullan (Staff Seat noktasini masanin sandalyesine koy).")]
  public bool buildStaffDesk = false;
  [Tooltip("Kurucunun oturdugu nokta (sandalyenin yeri). Bos birakilirsa varsayilan yer kullanilir.")]
  public Transform founderSeat;
  [Tooltip("Calisanin oturdugu nokta. Bos birakilirsa varsayilan yer kullanilir.")]
  public Transform staffSeat;
  [Tooltip("Ucretsiz baslangic masasinin yeri (masa + sandalye + bilgisayar kodla uretilir). Noktayi Scene'de tasi, dondur, buyut. Bos: kodun eski yeri. Eklemek icin menu: Indie Founder 3D/Add Starter Desk Point.")]
  public Transform starterDesk;

  /// <summary>S26: one size factor for desk, chair and PC (they never look squashed).</summary>
  public static float DeskScale(Transform t) { var s = t.lossyScale; return Mathf.Clamp((Mathf.Abs(s.x) + Mathf.Abs(s.y) + Mathf.Abs(s.z)) / 3, .3f, 3f); }
  void OnDrawGizmos() {
   if (starterDesk == null || Application.isPlaying) return; var p = starterDesk.position; var old = Gizmos.matrix;
   Gizmos.matrix = Matrix4x4.TRS(new Vector3(p.x, 0, p.z), Quaternion.Euler(0, starterDesk.eulerAngles.y, 0), Vector3.one * DeskScale(starterDesk));
   Gizmos.color = new Color(.62f, .44f, .28f, .85f); Gizmos.DrawCube(new Vector3(0, .72f, 0), new Vector3(1.4f, .06f, .8f)); Gizmos.DrawWireCube(new Vector3(0, .36f, 0), new Vector3(1.4f, .72f, .8f));
   Gizmos.color = new Color(.3f, .55f, .9f, .85f); Gizmos.DrawCube(new Vector3(0, 1, .1f), new Vector3(.6f, .4f, .05f));
   Gizmos.color = new Color(.18f, .2f, .26f, .85f); Gizmos.DrawCube(new Vector3(0, .45f, -.75f), new Vector3(.45f, .08f, .45f)); Gizmos.DrawCube(new Vector3(0, .75f, -.95f), new Vector3(.45f, .5f, .06f));
   Gizmos.matrix = old;
  }

  public static readonly Vector3 DefaultStaffSeat = new Vector3(.65f, 0, -1.65f);
  public Quaternion StaffSeatRot => staffSeat != null ? staffSeat.rotation : Quaternion.identity;
  public Quaternion FounderSeatRot => founderSeat != null ? founderSeat.rotation : Quaternion.identity;
  public Vector3 StaffSeat => staffSeat != null ? Flat(staffSeat.position) : DefaultStaffSeat;
  static Vector3 Flat(Vector3 p) => new Vector3(p.x, 0, p.z);
  public bool HasFounderSeat => founderSeat != null;
  public Vector3 FounderSeat => founderSeat != null ? Flat(founderSeat.position) : Vector3.zero;
 }
}
