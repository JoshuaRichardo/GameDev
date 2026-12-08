using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class TankShooting : MonoBehaviour
{
    private InputMaster controls;

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 4f; // Jeda antar tembakan (detik)
    private bool canShoot = true;
    private float siapTembakPada = 0f;

    [Header("Recoil Settings (Realistic)")]
    public Transform tankBody; // TARIK OBJECT 'BODY' KE SINI DI INSPECTOR
    public float recoilForce = 0.3f; // Jarak sentakan mundur
    public float recoilSpeed = 15f; // Kecepatan sentakan

    [Header("Effects")]
    public ParticleSystem muzzleFlash;
    public ParticleSystem smokeEffect;

    [Header("Audio")] // TAMBAHKAN INI
    public AudioSource shootSound; // TAMBAHKAN INI

    public int bulletDamage = 100; // One hit to kill enemy

    private void Awake() => controls = new InputMaster();
    private void OnEnable() => controls.Player.Enable();
    private void OnDisable() => controls.Player.Disable();

    private void Start()
    {
        // Pastikan nama "Attack" sesuai dengan di InputMaster kamu
        controls.Player.Attack.performed += _ => TryShoot();
    }

    void TryShoot()
    {
        if (canShoot && Time.timeScale > 0f) // tidak menembak saat pause
        {
            StartCoroutine(ShootRoutine());
        }
    }

    IEnumerator ShootRoutine()
    {
        canShoot = false;
        siapTembakPada = Time.time + fireRate;

        // 1. Munculkan Peluru
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Bullet bulletScript = bulletObj.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.shooter = gameObject;
                bulletScript.damage = bulletDamage;
            }
            
            ParticleSystem mf = muzzleFlash != null ? Instantiate(muzzleFlash, firePoint.position, firePoint.rotation) : null;
            if (mf != null)
            {
                var renderer = mf.GetComponent<ParticleSystemRenderer>();
                if (renderer != null)
                {
                    renderer.sortingLayerName = "Turet";
                    renderer.sortingOrder = 100; // Tetap 100 agar di atas peluru (90)
                }
                Destroy(mf.gameObject, 3f); // supaya efek tidak menumpuk
            }

            ParticleSystem se = smokeEffect != null ? Instantiate(smokeEffect, firePoint.position, firePoint.rotation) : null;
            if (se != null)
            {
                var renderer = se.GetComponent<ParticleSystemRenderer>();
                if (renderer != null)
                {
                    renderer.sortingLayerName = "Turet";
                    renderer.sortingOrder = 100;
                }
                Destroy(se.gameObject, 3f);
            }
        }

        // 2. Efek Visual
        if (muzzleFlash != null) muzzleFlash.Play();
        if (smokeEffect != null) smokeEffect.Play();

        // TAMBAHKAN BAGIAN INI UNTUK MEMUTAR SUARA
        if (shootSound != null)
        {
            shootSound.Play();
        }

        // 3. Efek Mundur Realistik
        StartCoroutine(ApplyRealRecoil());

        //FDebug.Log("Tiger 2 Menembak! Reloading...");

        // 4. Jeda Tembak (Reload)
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
        //Debug.Log("Ready to Fire!");
    }

    IEnumerator ApplyRealRecoil()
    {
        if (tankBody == null)
        {
            //Debug.LogError("Tarik object 'Body' ke kolom Tank Body di Inspector!");
            yield break;
        }

        // Arah mundur berlawanan dengan arah laras
        Vector3 totalMundur = -firePoint.right * recoilForce;

        // Digeser sedikit demi sedikit (bukan ditimpa posisinya), jadi gerakan tank tidak tersendat
        float t = 0;
        while (t < 1)
        {
            float sebelum = t;
            t = Mathf.Min(1f, t + Time.deltaTime * recoilSpeed);
            tankBody.position += totalMundur * (t - sebelum);
            yield return null;
        }

        //Debug.Log("Recoil Selesai");
    }

    // Indikator reload kecil di dekat kursor
    void OnGUI()
    {
        if (Time.timeScale <= 0f || Event.current.type != EventType.Repaint) return;

        float sisa = siapTembakPada - Time.time;
        if (sisa <= 0f) return;

        float progres = 1f - Mathf.Clamp01(sisa / fireRate);
        Vector2 mouse = Event.current.mousePosition;
        var bingkai = new Rect(mouse.x - 30, mouse.y + 24, 60, 8);

        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(bingkai, Texture2D.whiteTexture);
        GUI.color = new Color(1f, 0.65f, 0.1f);
        GUI.DrawTexture(new Rect(bingkai.x + 1, bingkai.y + 1, (bingkai.width - 2) * progres, bingkai.height - 2), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
