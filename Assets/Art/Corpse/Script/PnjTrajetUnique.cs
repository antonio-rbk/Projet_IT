using UnityEngine;

public class TrajetPNJUnique : MonoBehaviour
{
    [Header("Configuration du trajet")]
    public Transform[] waypoints;
    public float vitesse = 3f;
    public float vitesseRotation = 10f;

    private int indexActuel = 0;

    void OnEnable()
    {
        if (waypoints.Length == 0) return;

        indexActuel = 0;
        transform.position = waypoints[0].position;
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform cible = waypoints[indexActuel];

        transform.position = Vector3.MoveTowards(transform.position, cible.position, vitesse * Time.deltaTime);

        Vector3 direction = (cible.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * vitesseRotation);
        }

        if (Vector3.Distance(transform.position, cible.position) < 0.05f)
        {
            indexActuel++;

            if (indexActuel >= waypoints.Length)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
