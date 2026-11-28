using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private GameObject ImpactParticles;
    [SerializeField] private float rayLength = 0.5f; //raytracing eteenpäin bulletista
    [SerializeField] private LayerMask hitMask = ~0; // defaults to all layers

    private Rigidbody rb;
    private Vector3 prevPosition;
    private bool hasHit;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        prevPosition = transform.position;
        Invoke(nameof(Impact), 5f);
    }

    private void FixedUpdate()
    {
        if (hasHit) return;

        Vector3 currentPos = transform.position;
        Vector3 direction = currentPos - prevPosition;
        float distance = direction.magnitude;

        // nykyisestä kohdasta ja vähään pidemmälle, raytrace
        if (Physics.Raycast(prevPosition, direction.normalized, out RaycastHit hit, distance + rayLength, hitMask))
        {
            GameObject hitObj = hit.collider.gameObject;

            if (hitObj.CompareTag("Player") || hitObj.CompareTag("Bullet"))
            {
                prevPosition = currentPos;
                return;
            }

            if (hitObj.TryGetComponent(out Enemy target))
                target.TakeDamage(20);

            hasHit = true;
            Impact(hit.point);
        }

        prevPosition = currentPos;
    }

    //estää collision pelaajan tai toisien bullettien kanssa, ja vihollisten damagen ottaminen
    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        if (other.CompareTag("Player") || other.CompareTag("Bullet"))
            return;

        if (other.TryGetComponent(out Enemy target))
            target.TakeDamage(20);

        hasHit = true;
        Impact(transform.position);
    }

    private void Impact(Vector3 position)
    {
        GameObject impactParticles = Instantiate(ImpactParticles, position, Quaternion.identity);
        Destroy(impactParticles, 1.0f);
        Destroy(gameObject);
    }
}
