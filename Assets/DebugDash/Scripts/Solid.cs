using UnityEngine;

// Marca um colisor como "chão/parede". Também serve para o inimigo "enxergar" bordas e paredes.
public class Solid : MonoBehaviour
{
    public static bool At(Vector2 p)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(p);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].GetComponent<Solid>() != null) return true;
        }
        return false;
    }
}
