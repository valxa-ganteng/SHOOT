using UnityEngine;
using UnityEngine.Events;

public class ShootAndHidePlayer : MonoBehaviour
{
    [Header("Cover Settings")]
    public Transform coverPosition;
    public Transform peekPosition;
    public float moveSpeed = 10f;
    public bool isInCover = true;

    [Header("Shooting Settings")]
    public Camera playerCamera;
    public float fireRate = 0.25f;
    public float range = 100f;
    public int damage = 25;
    public int maxAmmo = 12;
    public int currentAmmo;
    public float reloadTime = 1.5f;

    [Header("Events")]
    public UnityEvent<int, int> onAmmoChanged;
    public UnityEvent onShoot;

    private float nextFireTime = 0f;
    private bool isReloading = false;

    void Start()
    {
        currentAmmo = maxAmmo;
        if (playerCamera == null) playerCamera = Camera.main;
        onAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    void Update()
    {
        HandleCoverPosition();

        if (isReloading) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            isInCover = !isInCover;
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && !isInCover && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0)
            {
                nextFireTime = Time.time + fireRate;
                Shoot();
            }
            else
            {
                StartCoroutine(Reload());
            }
        }
    }

    void HandleCoverPosition()
    {
        Transform target = isInCover ? coverPosition : peekPosition;
        if (target != null)
        {
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * moveSpeed);
        }
    }

    void Shoot()
    {
        currentAmmo--;
        onAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        onShoot?.Invoke();

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            HealthSystem targetHealth = hit.transform.GetComponent<HealthSystem>();
            if (targetHealth != null && !targetHealth.isPlayer)
            {
                targetHealth.TakeDamage(damage);
            }
        }
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        isReloading = false;
        onAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    public void ToggleCoverButton()
    {
        isInCover = !isInCover;
    }

    public void ShootButton()
    {
        if (!isReloading && !isInCover && currentAmmo > 0 && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }
}
