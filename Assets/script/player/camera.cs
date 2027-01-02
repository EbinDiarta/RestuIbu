using UnityEngine;

public class camera : MonoBehaviour
{
    public Transform player;
    public float speed = 5f;

    public Vector3 offset;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.Lerp(transform.position,targetPosition,speed*Time.deltaTime);
    }
}
