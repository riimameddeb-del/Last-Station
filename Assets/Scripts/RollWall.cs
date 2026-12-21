using UnityEngine;

public class RollWall : MonoBehaviour
{
    Collider[] colliders;
    PlayerMovement player;

    void Start()
    {
        colliders = GetComponentsInChildren<Collider>();
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (player == null) return;

        // Pendant la roulade (et la marge), le mur n'existe plus pour Amy
        bool passable = player.IsRolling;
        foreach (var c in colliders)
            if (c != null) c.enabled = !passable;
    }
}