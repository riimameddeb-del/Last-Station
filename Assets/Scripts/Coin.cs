using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotationSpeed = 120f;

    void Update()
    {
        // La pièce tourne sur elle-même
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.World);
    }
}