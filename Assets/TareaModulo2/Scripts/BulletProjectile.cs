using UnityEngine;

public class BulletProjectile : MonoBehaviour

{
    [Header("Projectile Settings")]
    [SerializeField] private float lifeTime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Avisar a la lata para que sume puntos
        BottleTarjet target = collision.collider.GetComponentInParent<BottleTarjet>();
        if (target != null)
            target.Hit();

        Rigidbody targetRigidbody =
            collision.collider.GetComponentInParent<Rigidbody>();

        if (targetRigidbody != null && !targetRigidbody.isKinematic)
        {
            Vector3 direction =
                (collision.transform.position - transform.position).normalized;

            targetRigidbody.AddForce(
                direction * 3f,
                ForceMode.Impulse
            );
        }

        Destroy(gameObject);
    }
}