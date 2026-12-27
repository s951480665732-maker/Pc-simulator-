using UnityEngine;

/// <summary>Lightweight cat idle/wander behaviour; no NavMesh package required.</summary>
public class CatWander : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 3f;
    [SerializeField] private float moveSpeed = 1.1f;
    [SerializeField] private float waitMin = 1f;
    [SerializeField] private float waitMax = 4f;
    private Vector3 destination;
    private float wait;
    private bool moving;
    private void Start() { PickDestination(); }
    private void Update()
    {
        if (!moving)
        {
            wait -= Time.deltaTime;
            if (wait <= 0f) PickDestination();
            return;
        }
        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.magnitude < 0.15f) { moving = false; wait = Random.Range(waitMin, waitMax); return; }
        transform.position += flat.normalized * moveSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 5f * Time.deltaTime);
    }
    private void PickDestination()
    {
        Vector2 point = Random.insideUnitCircle * wanderRadius;
        destination = transform.position + new Vector3(point.x, 0f, point.y);
        moving = true;
    }
}
