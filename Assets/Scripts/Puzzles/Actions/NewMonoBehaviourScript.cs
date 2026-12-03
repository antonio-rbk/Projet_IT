using UnityEngine;
using UnityEngine.Events;

public class TagChecker_NEW : MonoBehaviour
{
    [SerializeField] private string requiredItemID = "Key";
    [SerializeField] private Transform snapPoint; // Point où la clé vient se fixer
    [SerializeField] private UnityEvent onKeyInserted;// Événement Unity (ex: ouvrir porte, allumer lumière)
    [SerializeField] private UnityEvent onKeyRemoved;
    [SerializeField] private bool dynamicInteract;
    private int leaveStatus = 0;
    private bool isSolved = false;
    private bool waitingHold = false;
    private GameObject triggerItem;



    private void OnTriggerEnter(Collider other)
    {



        // On cherche le composant KeyIdentity sur l'objet ou ses parents
        ItemTag item = other.GetComponentInParent<ItemTag>();

        triggerItem = other.gameObject;


        if (item != null && item.ItemID == requiredItemID && dynamicInteract == false)
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
            AcceptItem(item);
        }
    }

    private void OnTriggerExit(Collider other)
    {

        waitingHold = false;

        triggerItem = null;


        if (isSolved == true)
        {
            isSolved = false;
            onKeyRemoved?.Invoke();


        }




    }

    private void Update()
    {
        if (triggerItem == null || dynamicInteract == false) return;

        if (triggerItem.GetComponent<InteractableObject>().IsHeld == false && triggerItem.GetComponent<ItemTag>() != null && isSolved == false /*&& triggerItem.GetComponent<ItemTag>().ItemID == requiredItemID*/)
        {


            AcceptItem(triggerItem.GetComponent<ItemTag>());

        }


    }

    private void AcceptItem(ItemTag item)
    {

        waitingHold = true;

        if (isSolved == true) return;


        if (dynamicInteract == true) gameObject.GetComponent<BoxCollider>().enabled = false;

        // 1. Force le relâchement si le joueur tenait l'objet
        if (item.TryGetComponent(out IInteractable interactable))
        {
            interactable.OnInteractEnd();
        }

        // 2. Bloque la physique et les interactions futures
        if (item.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }








        // 3. Magnetise / Snap la clé sur le socle
        item.transform.position = snapPoint.position;
        item.transform.rotation = snapPoint.rotation;
        item.transform.SetParent(snapPoint);



        // 4. Déclenche la suite du puzzle (configurable dans l'Inspector)
        if (triggerItem.GetComponent<ItemTag>().ItemID == requiredItemID)
        {

            onKeyInserted?.Invoke();
            isSolved = true;
        }



        if (item.TryGetComponent(out InteractableObject grabbable) && dynamicInteract == false)
        {

            grabbable.isGrabbable = false; // L'objet ne peut plus être attrapé

        }

        if (isSolved == true && dynamicInteract == false) return;
        gameObject.GetComponent<BoxCollider>().enabled = true;

    }
}