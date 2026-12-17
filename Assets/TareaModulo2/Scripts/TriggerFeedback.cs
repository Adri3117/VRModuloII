using UnityEngine;

public class TriggerFeedback : MonoBehaviour
{
    [Header("Referencias")]
    public Renderer[] weaponRenderers;
    public Transform firePoint;
    public GameObject reticle;

    [Header("Ajustes")]
    public OVRInput.Controller controller = OVRInput.Controller.RTouch;
    public Color idleColor = Color.white;
    public Color pressedColor = Color.red;
    public float reticleMaxDistance = 15f;
    public float triggerThreshold = 0.05f;

    void Update()
    {
        // 1. Valor del gatillo (0 a 1) -> color del arma
        float trigger = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        Color c = Color.Lerp(idleColor, pressedColor, trigger);

        foreach (var r in weaponRenderers)
            if (r) r.material.color = c;

        // 2. Dedo cerca/tocando el gatillo, o gatillo apretado -> mira visible
        bool showReticle =
            OVRInput.Get(OVRInput.NearTouch.PrimaryIndexTrigger, controller) ||
            OVRInput.Get(OVRInput.Touch.PrimaryIndexTrigger, controller) ||
            trigger > triggerThreshold;

        if (reticle)
        {
            reticle.SetActive(showReticle);
            if (showReticle) PlaceReticle();
        }
    }

    void PlaceReticle()
    {
        Vector3 pos = firePoint.position + firePoint.forward * reticleMaxDistance;

        RaycastHit[] hits = Physics.RaycastAll(
            firePoint.position, firePoint.forward, reticleMaxDistance);

        float closest = float.MaxValue;

        foreach (RaycastHit h in hits)
        {
            // Ignorar balas y la propia mira
            if (h.collider.GetComponentInParent<BulletProjectile>() != null) continue;
            if (reticle && h.collider.transform.IsChildOf(reticle.transform)) continue;

            if (h.distance < closest)
            {
                closest = h.distance;
                pos = h.point;
            }
        }

        reticle.transform.position = pos;

        if (Camera.main)
            reticle.transform.rotation = Quaternion.LookRotation(
                reticle.transform.position - Camera.main.transform.position);
    }
}