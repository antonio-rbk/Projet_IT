using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace StarterAssets
{
    public class DeathManager : MonoBehaviour
    {
        public int chronoMaxSecondes;
        private int currentTime;
        
        public UnityEvent _beforeDeathEvents;
        public int tempsEntreEventsEtMort;
        public UnityEvent TransitionManager;
        

        private void Start()
        {
            currentTime = chronoMaxSecondes;
            StartCoroutine(Chrono());
        }

        private IEnumerator Chrono()
        {
            yield return new WaitForSeconds(1);
            if (currentTime > 0)
            {
                currentTime -= 1;
                StartCoroutine(Chrono());
            }
            else
            {
                _beforeDeathEvents.Invoke();
                yield return new WaitForSeconds(tempsEntreEventsEtMort);
                TransitionManager.Invoke();
            }
        }
    }
}