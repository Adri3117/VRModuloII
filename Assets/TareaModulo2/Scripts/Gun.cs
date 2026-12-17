using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Referencias")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public AudioSource audioSource;
    public AudioClip shotSound;
    public ParticleSystem muzzleFlash; // opcional

    [Header("Ajustes")]
    public float bulletSpeed = 30f;
    public float fireRate = 0.2f;
    public OVRInput.Controller controller = OVRInput.Controller.RTouch;

    [Header("Vibración")]
    public float vibrationDuration = 0.1f;
    public float vibrationFrequency = 1f;
    public float vibrationAmplitude = 0.5f;

    [Header("Corrección de rotación de la bala (grados)")]
    public Vector3 bulletRotationOffset = new Vector3(0, 90, 0);

    float nextFireTime;

    void Update()
    {
        bool pressed = OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, controller);

        if (pressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogError("Falta asignar Bullet Prefab o Fire Point en el Inspector");
            return;
        }

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation * Quaternion.Euler(bulletRotationOffset)
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = firePoint.forward * bulletSpeed;

        if (audioSource && shotSound)
            audioSource.PlayOneShot(shotSound);

        if (muzzleFlash)
            muzzleFlash.Play();

        StartCoroutine(VibrateRoutine(vibrationDuration));
    }

    IEnumerator VibrateRoutine(float duration)
    {
        OVRInput.SetControllerVibration(vibrationFrequency, vibrationAmplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }
}