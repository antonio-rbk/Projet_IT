using UnityEngine;

public class ZoneChangementAnim : MonoBehaviour
{
    // Le nom du Trigger créé dans l'Animator du PNJ
    public string nomDuTrigger = "NouvelleAnim";

    private void OnTriggerEnter(Collider other)
    {
        // Vérifie que c'est bien le PNJ qui entre dans la zone (via son Tag)
        if (other.CompareTag("PNJ"))
        {
            // Récupère l'Animator du PNJ et active le trigger
            Animator animPNJ = other.GetComponent<Animator>();
            if (animPNJ != null)
            {
                animPNJ.SetTrigger(nomDuTrigger);
            }
        }
    }
}
