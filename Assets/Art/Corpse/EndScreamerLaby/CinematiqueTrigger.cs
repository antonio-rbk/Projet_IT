using StarterAssets;
using UnityEngine;

public class CinematiqueTrigger : MonoBehaviour
{
    private GameObject player;

    public void LancerCinematique()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            var controller = player.GetComponent<FirstPersonController>();
            if (controller != null) controller.enabled = false;

            var charController = player.GetComponent<CharacterController>();
            if (charController != null) charController.enabled = false;
        }
    }

    public void FinCinematique()
    {
        if (player != null)
        {
            var controller = player.GetComponent<FirstPersonController>();
            if (controller != null) controller.enabled = true;

            var charController = player.GetComponent<CharacterController>();
            if (charController != null) charController.enabled = true;
        }
    }
}
