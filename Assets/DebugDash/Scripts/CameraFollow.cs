using UnityEngine;

// Câmera que segue o jogador na horizontal, sem sair dos limites da fase.
public class CameraFollow : MonoBehaviour
{
    Transform target;
    float minX, maxX, y;
    Camera cam;

    public void Setup(Transform t, float left, float right, float centerY)
    {
        target = t;
        minX = left;
        maxX = right;
        y = centerY;
        cam = GetComponent<Camera>();
        if (target != null && cam != null) transform.position = Desired();
    }

    Vector3 Desired()
    {
        float half = cam.orthographicSize * cam.aspect;
        float lo = minX + half;
        float hi = maxX - half;
        float x = (lo > hi) ? (minX + maxX) * 0.5f : Mathf.Clamp(target.position.x, lo, hi);
        return new Vector3(x, y, -10f);
    }

    void LateUpdate()
    {
        if (target == null || cam == null) return;
        transform.position = Vector3.Lerp(transform.position, Desired(), 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
    }
}
