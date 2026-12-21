using System.Collections;
using UnityEngine;

public class ActivationTimer : MonoBehaviour
{
    [Header("Paramètres")]
    public GameObject objetAActiver;
    public float delaiEnSecondes = 2.6f;

    void Start()
    {
        if (objetAActiver != null)
        {
            StartCoroutine(ActiverApresDelai());
        }
    }

    IEnumerator ActiverApresDelai()
    {
        yield return new WaitForSeconds(delaiEnSecondes);

        objetAActiver.SetActive(true);
    }
}

