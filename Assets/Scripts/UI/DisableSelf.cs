using System.Collections;
using UnityEngine;


namespace UI
{
    public class DisableSelf : MonoBehaviour
    {

        public GameObject Itself;
        private int TimeDisplayed;
        
        public void StartCooldown(int seconds)
        {
            Itself.SetActive(true);
            TimeDisplayed = seconds;
            StartCoroutine(Chrono());
        }

        private IEnumerator Chrono()
        {
            yield return new WaitForSeconds(1);
            if (TimeDisplayed > 0)
            {
                TimeDisplayed -= 1;
                StartCoroutine(Chrono());
            }
            else
            {
                Itself.SetActive(false);
            }
        }
        
    }
}