using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [Header("Referencias")]
    public Light spotLight;
    public AudioSource clickSound; // opcional

    [Header("Ajustes")]
    public OVRInput.Controller controller = OVRInput.Controller.RTouch;

    void Start()
    {
        if (spotLight) spotLight.enabled = false;
    }

    void Update()
    {
        // Botón A del mando derecho
        if (OVRInput.GetDown(OVRInput.Button.One, controller))
        {
            spotLight.enabled = !spotLight.enabled;
            if (clickSound) clickSound.Play();
        }
    }
}

