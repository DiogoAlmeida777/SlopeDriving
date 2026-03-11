using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private Vector3 posOffset;
    [SerializeField] private Vector3 rotationOffset;

    void LateUpdate()
    {
        transform.position = player.transform.position + player.transform.rotation * posOffset;
        transform.rotation = player.transform.rotation * Quaternion.Euler(rotationOffset);
    }
}
