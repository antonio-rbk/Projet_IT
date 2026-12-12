using System.Collections;
using UnityEngine;

public class ActivationTimer : MonoBehaviour
{
    [Header("Paramètres")]
    public GameObject objetAActiver;
    public float delaiEnSecondes = 2.6f; // Ex: 156 frames à 60 FPS

    void Start()
    {
        // Lance le compte à rebours dès le début de la scène
        if (objetAActiver != null)
        {
            StartCoroutine(ActiverApresDelai());
        }
    }

    IEnumerator ActiverApresDelai()
    {
        // Attend le nombre de secondes défini
        yield return new WaitForSeconds(delaiEnSecondes);

        // Active l'objet
        objetAActiver.SetActive(true);
    }
}

