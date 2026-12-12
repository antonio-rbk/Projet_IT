using System.Collections;
using UnityEngine;

public class SonAleatoire : MonoBehaviour
{
    public AudioClip[] listeSons;
    public float delaiMinimum = 3f;
    public float delaiMaximum = 10f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        StartCoroutine(JouerSonAleatoire());
    }

    IEnumerator JouerSonAleatoire()
    {
        while (true)
        {
            float attente = Random.Range(delaiMinimum, delaiMaximum);
            yield return new WaitForSeconds(attente);

            if (listeSons != null && listeSons.Length > 0 && audioSource != null)
            {
                AudioClip son = listeSons[Random.Range(0, listeSons.Length)];
                audioSource.PlayOneShot(son);
            }
        }
    }
}
