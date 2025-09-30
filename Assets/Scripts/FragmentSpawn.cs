using UnityEngine;

public class FragmentSpawn: MonoBehaviour
{
    public GameObject clonePrefab;   // Prefab del clon
    public float cloneSpeed = 5f;    // Velocidad de los clones
    private bool hasSplit = false;   // Para evitar clonación infinita

    private void OnCollisionEnter(Collision collision)
    {
        if (hasSplit) return; // Si ya se dividió, no lo hace de nuevo
        hasSplit = true;

        // Posiciones de los clones
        Vector3 posRight = transform.position + Vector3.right * 0.5f;
        Vector3 posLeft  = transform.position + Vector3.left * 0.5f;

        // Crear clones
        GameObject cloneRight = Instantiate(clonePrefab, posRight, transform.rotation);
        GameObject cloneLeft  = Instantiate(clonePrefab, posLeft, transform.rotation);

        // Darles Rigidbody y aplicar velocidad
        Rigidbody rbRight = cloneRight.GetComponent<Rigidbody>();
        Rigidbody rbLeft  = cloneLeft.GetComponent<Rigidbody>();

        if (rbRight != null) rbRight.linearVelocity = Vector3.right * cloneSpeed;
        if (rbLeft != null)  rbLeft.linearVelocity  = Vector3.left * cloneSpeed;

        // Destruir el objeto original
        Destroy(gameObject);
    }
}
