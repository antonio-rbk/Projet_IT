using UnityEngine;

public class DeclencheurTrajetPNJ : MonoBehaviour
{
    public GameObject pnjAActiver;
    public bool declencherUneSeuleFois = true;
    private bool dejaDeclenche = false;

    void OnTriggerEnter(Collider other)
    {
        if (dejaDeclenche && declencherUneSeuleFois) return;

        if (other.CompareTag("Player"))
        {
            pnjAActiver.SetActive(true);
            dejaDeclenche = true;
        }
    }
}
