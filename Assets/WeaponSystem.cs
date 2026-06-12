using UnityEngine;
using TMPro;
using System.Collections;

public class WeaponSystem : MonoBehaviour
{
    public float damage = 35f;
    public float range = 100f;
    public float fireRate = 0.1f;
    public int maxAmmo = 30;
    public float reloadTime = 2f;
    public float normalFOV = 60f;
    public float aimFOV = 30f;
    public float adsSpeed = 10f;

    public Camera fpsCam;
    public Transform muzzlePoint; 
    public ParticleSystem muzzleFlash;
    public AudioSource shootSound;
    public TextMeshProUGUI ammoText;

    // Noul sistem de laser
    public LineRenderer bulletTrail; 

    private int currentAmmo;
    private bool isReloading = false;
    private float nextFire = 0f;

    void Start() { currentAmmo = maxAmmo; UpdateAmmoUI(); }

    void Update()
    {
        if (isReloading) return;

        if (currentAmmo <= 0 || (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo))
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }

        if (Input.GetButton("Fire2"))
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, aimFOV, adsSpeed * Time.deltaTime);
        else
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, normalFOV, adsSpeed * Time.deltaTime);
    }

    IEnumerator Reload()
    {
        isReloading = true;
        ammoText.text = "RELOADING...";
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
        isReloading = false;
    }

    void Shoot()
    {
        currentAmmo--;
        UpdateAmmoUI();
        if (muzzleFlash != null) muzzleFlash.Play();
        if (shootSound != null) shootSound.Play();

        RaycastHit hit;
        Vector3 targetPoint; // Aici loveste glontul

        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            targetPoint = hit.point; // Daca loveste un perete sau inamic
            EnemyAI enemy = hit.transform.GetComponent<EnemyAI>();
            if (enemy != null) enemy.TakeDamage(damage);
        }
        else
        {
            targetPoint = fpsCam.transform.position + fpsCam.transform.forward * range; // Daca tragi in cer
        }

        // Arata raza laser vizuala
        if (bulletTrail != null) StartCoroutine(SpawnTrail(targetPoint));
    }

    IEnumerator SpawnTrail(Vector3 hitPoint)
    {
        GameObject trail = Instantiate(bulletTrail.gameObject, muzzlePoint.position, Quaternion.identity);
        LineRenderer line = trail.GetComponent<LineRenderer>();
        line.SetPosition(0, muzzlePoint.position);
        line.SetPosition(1, hitPoint);

        yield return new WaitForSeconds(0.05f); // Apare o fractiune de secunda
        Destroy(trail);
    }

    void UpdateAmmoUI() { if (ammoText != null) ammoText.text = currentAmmo + " / " + maxAmmo; }
}