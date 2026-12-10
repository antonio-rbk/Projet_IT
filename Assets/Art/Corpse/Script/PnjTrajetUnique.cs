using UnityEngine;

public class TrajetPNJUnique : MonoBehaviour
{
    [Header("Configuration du trajet")]
    public Transform[] waypoints;
    public float vitesse = 3f;
    public float vitesseRotation = 10f; // Optionnel : pour tourner vers le point (3D)

    private int indexActuel = 0;

    // OnEnable s'exécute automatiquement chaque fois que vous faites SetActive(true)
    void OnEnable()
    {
        if (waypoints.Length == 0) return;

        // Réinitialise le trajet au point 1 (index 0) à chaque activation
        indexActuel = 0;
        transform.position = waypoints[0].position;
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform cible = waypoints[indexActuel];

        // 1. Déplacement vers le point actuel (Utilisez Vector2.MoveTowards si jeu 2D)
        transform.position = Vector3.MoveTowards(transform.position, cible.position, vitesse * Time.deltaTime);

        // 2. Rotation fluide vers la cible (À supprimer si vous êtes en 2D vue de côté/dessus)
        Vector3 direction = (cible.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * vitesseRotation);
        }

        // 3. Vérification de l'arrivée au point actuel
        if (Vector3.Distance(transform.position, cible.position) < 0.05f)
        {
            indexActuel++;

            // Si on a dépassé le dernier point, on désactive le PNJ
            if (indexActuel >= waypoints.Length)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
