using UnityEngine;

public class DeclencheurTrajetPNJ : MonoBehaviour
{
    public GameObject pnjAActiver;
    public bool declencherUneSeuleFois = true;
    private bool dejaDeclenche = false;

    // Utilisez OnTriggerEnter2D(Collider2D other) si votre jeu est en 2D
    void OnTriggerEnter(Collider other)
    {
        if (dejaDeclenche && declencherUneSeuleFois) return;

        // Vérifie que c'est bien le joueur qui touche la zone
        if (other.CompareTag("Player"))
        {
            pnjAActiver.SetActive(true);
            dejaDeclenche = true;
        }
    }
}

