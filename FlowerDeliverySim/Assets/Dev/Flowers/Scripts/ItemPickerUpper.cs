using System.Collections.Generic;
using UnityEngine;

public class ItemPickerUpper : MonoBehaviour
{
    public GameObject potentialItemToPickUp;
    public GameObject potentialCustomer;
    public GameObject activeItem;
    public Transform positionToHoldItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            TryToPickUpItem();
        }

        if (Input.GetKeyDown(KeyCode.Q) && activeItem != null)
        {
            DropItem();
        }
    }

    public void TryToPickUpItem()
    {
        if (potentialItemToPickUp != null)
        {
            activeItem = potentialItemToPickUp;
            potentialItemToPickUp = null;
            activeItem.transform.SetParent(positionToHoldItem);
            activeItem.transform.position = positionToHoldItem.position;
        }
        else
        {
            Debug.LogWarning("No item to pick up");
        }
    }

    public void DropItem()
    {
        if (potentialCustomer != null)
        {
            Debug.Log("activeItem " + activeItem);
            Debug.Log("potentialCustomer " + potentialCustomer);
            activeItem.transform.SetParent(potentialCustomer.transform);
            Debug.Log("You delivered the flower!");
            activeItem.GetComponent<PickUpabbleItem>().delivered = true;
            
            //Adds the score of the item to the score manager
            ScoreManager.Instance.UpdateScore(activeItem.GetComponent<PickUpabbleItem>().scoreValue);
        }
        else 
        {
            activeItem.transform.SetParent(null);
            activeItem.transform.position = new Vector3(activeItem.transform.position.x, 0, activeItem.transform.position.z);
        }
        activeItem = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PickUpabbleItem>() && !other.GetComponent<PickUpabbleItem>().delivered)
        {
            potentialItemToPickUp = other.gameObject;
            Debug.LogWarning("There's an item we can pick up -- Press Enter to pick it up");
        }
        if (other.tag == "Customer")
        {
            potentialCustomer = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == potentialItemToPickUp)
        {
            if (potentialItemToPickUp != null)
            { 
                potentialItemToPickUp = null;
            }

            if (activeItem != null)
            { 
                activeItem = null;
            }

            Debug.LogWarning("No more item to pick up");
        }

        if (other.gameObject.tag == "Customer")
        {
            potentialCustomer = null;
        }
    }
}
