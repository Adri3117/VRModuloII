using UnityEngine;

public class BottleTarjet : MonoBehaviour

{
    public int points = 10;
    public AudioClip hitSound;   // opcional
    public bool destroyOnHit = false;

    bool alreadyHit;

    public void Hit()
    {
        if (alreadyHit) return;
        alreadyHit = true;

        if (GameManager.Instance != null)
            GameManager.Instance.AddPoints(points);
        else
            Debug.LogWarning("No hay GameManager en la escena");

        if (hitSound)
            AudioSource.PlayClipAtPoint(hitSound, transform.position);

        if (destroyOnHit)
            Destroy(gameObject, 1f);
    }
}