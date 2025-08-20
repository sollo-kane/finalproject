using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // GameObject ya mchezaji kamera itamfuata
    public Transform target;

    // Umbali wa kamera kutoka kwa mchezaji
    public Vector3 offset = new Vector3(0f, 7f, -10f); // Marekebisho: Juu zaidi na nyuma zaidi

    // Kasi ya kamera kumfuata mchezaji
    public float smoothSpeed = 5f;

    // Marekebisho ya mzunguko wa kamera ili ielekee mchezaji
    public float lookAtOffset = 1.5f; // Inarekebisha pointi ya kuangalia juu kidogo ya mchezaji (imeongezwa)

    // LateUpdate inaitwa baada ya Update zote
    // Hii ni muhimu kwa kamera ili kuhakikisha mchezaji ameshasogea
    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Camera target (Player) is not assigned in CameraFollow script!");
            return;
        }

        // Hesabu nafasi inayotakiwa ya kamera
        Vector3 desiredPosition = target.position + offset;

        // Tumia Lerp kusogeza kamera polepole kuelekea nafasi inayotakiwa
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Fanya kamera imwangalie mchezaji (au juu kidogo yake)
        Vector3 lookAtPoint = target.position + Vector3.up * lookAtOffset;
        transform.LookAt(lookAtPoint);
    }
}