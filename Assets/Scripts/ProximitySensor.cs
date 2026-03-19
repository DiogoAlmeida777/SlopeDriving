using System;
using UnityEngine;

public class ProximitySensor : MonoBehaviour
{
    [SerializeField] private string targetTag = "Player";
    private GameObject target;
    [SerializeField] private float detectionDistance = 10.0f;
    public Action<Vector3> onTargetDetected;

    void Awake()
    {
        target = GameObject.FindGameObjectWithTag(targetTag);
        if (target == null)
        {
            Debug.LogError($"No GameObject with tag '{targetTag}' found in the scene.");
        }
    }

    void Start()
    {
        if (target != null)
            InvokeRepeating("calculateDistance", 0.0f, 0.1f);
    }

    void calculateDistance()
    {
        float distance = Vector3.Distance(transform.position, target.transform.position);
        if (distance < detectionDistance)
        {
            Vector3 direction = (target.transform.position - transform.position).normalized;
            onTargetDetected?.Invoke(direction);
        }

    }
}
