using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                 // Amy
    public PlayerCollision playerState;      // Amy (script PlayerCollision)
    public Vector3 offset = new Vector3(0, 3, -6);

    float z;
    float normalGap;
    Quaternion fixedRotation;

    void Start()
    {
        z = target.position.z + offset.z;
        normalGap = -offset.z;
        transform.position = new Vector3(0, target.position.y + offset.y, z);
        transform.LookAt(target.position + Vector3.up * 1.2f);
        fixedRotation = transform.rotation;   // angle fixe : la caméra ne suit plus Amy du regard
    }

    void LateUpdate()
    {
        if (target == null || playerState == null) return;

        if (!playerState.IsDead)
        {
            float gap = target.position.z - z;
            float speed = playerState.NormalSpeed;   // la caméra avance toujours à vitesse normale

            // Quand Amy a repris sa vitesse, la caméra recule doucement (en 30 s) vers la distance normale
            if (!playerState.IsSlowed && gap < normalGap)
                speed -= playerState.RestoreRate;

            z += speed * Time.deltaTime;
        }

        transform.position = new Vector3(0, target.position.y + offset.y, z);
        transform.rotation = fixedRotation;
    }
}