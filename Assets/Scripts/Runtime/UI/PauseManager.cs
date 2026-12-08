using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Masukkan Panel_MenuPause ke sini")]
    public GameObject layarMenuPause;

    private bool SedangPause => layarMenuPause != null && layarMenuPause.activeSelf;

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            if (SedangPause) FungsiLanjut();
            else if (Time.timeScale > 0f) FungsiPause(); // abaikan saat layar menang / kalah
        }
        else if (SedangPause && kb.rKey.wasPressedThisFrame)
        {
            FungsiRestart();
        }
    }

    public void FungsiPause()
    {
        layarMenuPause.SetActive(true); // Memunculkan menu gelap
        Time.timeScale = 0f;            // Membekukan waktu (semua tank berhenti)
    }

    public void FungsiLanjut()
    {
        layarMenuPause.SetActive(false); // Menyembunyikan menu
        Time.timeScale = 1f;             // Menjalankan waktu kembali
    }

    public void FungsiKeluar()
    {
        Time.timeScale = 1f; // Sangat penting agar waktu normal lagi sebelum keluar
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void FungsiRestart()
    {
        PlayerTank pemain = FindAnyObjectByType<PlayerTank>();
        if (pemain != null && pemain.TryGetComponent(out TankHealth darah))
        {
            darah.UlangiLevel(); // sekaligus mengisi penuh darah
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        if (!SedangPause) return;

        float skala = Screen.height / 1080f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(skala, skala, 1f));
        var gaya = new GUIStyle(GUI.skin.label) { fontSize = 30, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, 1010, Screen.width / skala, 50), "Esc: lanjut    R: ulangi level", gaya);
    }
}
