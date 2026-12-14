using UnityEngine;

// Espinhos: machucam o jogador ao encostar.
public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) { Hit(other); }
    void OnTriggerStay2D(Collider2D other) { Hit(other); }

    void Hit(Collider2D other)
    {
        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null) p.Hurt(transform.position.x);
    }
}
