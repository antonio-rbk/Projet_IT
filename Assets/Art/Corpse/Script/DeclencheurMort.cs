using UnityEngine;

public class DeclencheurMort : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Récupère l'Animator sur le PNJ (ou sur ses parents/enfants)
        Animator anim = other.GetComponentInParent<Animator>();

        // Vérifie que c'est bien ton PNJ grâce à son AnimatorController
        if (anim != null && anim.runtimeAnimatorController.name == "WalkAndDeath")
        {
            anim.SetTrigger("Death");
        }
    }
}
