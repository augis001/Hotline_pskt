using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotgunShoot : MonoBehaviour
{
    [Header("Weapon Settings")]
    public int pelletCount = 8;
    public float spreadAngle = 15f;
    public float range = 20f;
    public Transform firePoint;
    public float fireRate = 1.2f;
    public float pelletThickness = 0.2f;
    public LayerMask hitLayers;

    [Header("Visuals & Audio")]
    public GameObject tracerPrefab;
    public AudioSource weaponAudioSource;
    public AudioClip shootSound;
    public AudioClip cockSound;
    public float cockDelay = 0.5f;

    [Header("Shell Ejection")]
    public GameObject shellPrefab;
    public Transform ejectPoint;
    public float ejectForce = 5f;

    [Header("Mechanics")]
    public float finisherDistance = 5f;

    private float nextFireTime = 0f;
    private DynamicAudioManager audioManager;
    private bool queueShot = false;

    void Start()
    {
        audioManager = FindObjectOfType<DynamicAudioManager>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            queueShot = true;
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        if (queueShot)
        {
            queueShot = false;
            ExecuteShoot();
        }
    }

    void ExecuteShoot()
    {
        bool finisherTriggered = false;

        if (weaponAudioSource != null && shootSound != null)
        {
            weaponAudioSource.PlayOneShot(shootSound);
            Invoke("PlayCockSound", cockDelay);
        }

        if (audioManager != null)
        {
            audioManager.DuckMusic();
        }

        Vector3 flatForward = firePoint.forward;
        flatForward.y = 0f;

        if (flatForward.sqrMagnitude > 0.001f)
            flatForward.Normalize();
        else
            flatForward = transform.forward;

        for (int i = 0; i < pelletCount; i++)
        {
            float randomAngle = Random.Range(-spreadAngle, spreadAngle);
            Vector3 shootDirection = Quaternion.Euler(0, randomAngle, 0) * flatForward;

            Vector3 hitPoint;
            RaycastHit hit;

            if (Physics.SphereCast(firePoint.position, pelletThickness, shootDirection, out hit, range, hitLayers))
            {
                hitPoint = hit.point;

                if (hit.collider.CompareTag("Enemy"))
                {
                    EnemyAI enemy = hit.collider.GetComponent<EnemyAI>();

                    if (hit.distance <= finisherDistance && !finisherTriggered)
                    {
                        finisherTriggered = true;

                        if (audioManager != null)
                            audioManager.PlayFinisher();

                        if (enemy != null) enemy.Die();
                        else Destroy(hit.collider.gameObject);
                    }
                    else if (!finisherTriggered)
                    {
                        if (enemy != null) enemy.Die();
                        else Destroy(hit.collider.gameObject);
                    }
                }
            }
            else
            {
                hitPoint = firePoint.position + shootDirection * range;
            }

            if (tracerPrefab != null)
            {
                GameObject tracer = Instantiate(tracerPrefab, firePoint.position, Quaternion.identity);
                tracer.GetComponent<TracerLine>().Setup(firePoint.position, hitPoint);
            }
        }

        if (!finisherTriggered && audioManager != null)
        {
            audioManager.SwitchToCombat();
        }
    }

    private void PlayCockSound()
    {
        if (weaponAudioSource != null && cockSound != null)
        {
            weaponAudioSource.PlayOneShot(cockSound);
        }

        if (shellPrefab != null && ejectPoint != null)
        {
            GameObject shell = Instantiate(shellPrefab, ejectPoint.position, ejectPoint.rotation);

            Rigidbody shellRb = shell.GetComponent<Rigidbody>();
            if (shellRb != null)
            {
                Vector3 ejectDirection = ejectPoint.right + (Vector3.up * 0.5f);
                shellRb.AddForce(ejectDirection * ejectForce, ForceMode.Impulse);

                Vector3 randomSpin = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f));
                shellRb.AddTorque(randomSpin * ejectForce, ForceMode.Impulse);
            }

            Destroy(shell, 3f);
        }
    }
}