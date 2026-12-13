using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AfficherZoneSon : MonoBehaviour
{
    [Header("Apparence de la zone")]
    [Tooltip("Choisissez la couleur et l'opacité de la sphère")]
    public Color couleurZone = new Color(0f, 0.8f, 1f, 0.4f); // Bleu cyan par défaut

    [Tooltip("Afficher une sphère pleine (translucide) en plus du contour")]
    public bool afficherSpherePleine = false;

    void OnDrawGizmos()
    {
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null)
        {
            Gizmos.color = couleurZone;

            // Dessine le contour (fil de fer)
            Gizmos.DrawWireSphere(transform.position, audio.maxDistance);

            // Optionnel : dessine une sphère pleine légèrement plus transparente
            if (afficherSpherePleine)
            {
                Gizmos.color = new Color(couleurZone.r, couleurZone.g, couleurZone.b, couleurZone.a * 0.25f);
                Gizmos.DrawSphere(transform.position, audio.maxDistance);
            }
        }
    }
}
