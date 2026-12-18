using System.Collections.Generic;
using UnityEngine;

public class ItemPickerUpper : MonoBehaviour
{
    public GameObject potentialItemToPickUp;
    public GameObject potentialCustomer;
    public GameObject activeItem;
    public Transform positionToHoldItem;

    public bool enablePickup;

    bool canReceiveItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canReceiveItem = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (enablePickup && Input.GetKeyDown(KeyCode.Return))
        {
            if (activeItem != null && potentialCustomer != null)
            {
                TryGiveItemToCutomer();
            }

            TryToPickUpItem();
        }

        if (enablePickup && Input.GetKeyDown(KeyCode.Q) && activeItem != null)
        {
            DropItem();
        }
    }

    public void TryToPickUpItem()
    {
        if (potentialItemToPickUp != null && activeItem == null)
        {
            activeItem = potentialItemToPickUp;
            potentialItemToPickUp = null;
            activeItem.transform.SetParent(positionToHoldItem);
            activeItem.transform.position = positionToHoldItem.position;

            GameplayManager.Instance.itemPickupSound.pitch = Random.Range(0.9f, 1.1f);
            GameplayManager.Instance.itemPickupSound.Play();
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
            //ScoreManager.Instance.UpdateScore(activeItem.GetComponent<PickUpabbleItem>().scoreValue);
        }
        else 
        {
            activeItem.transform.SetParent(null);
            activeItem.transform.position = new Vector3(activeItem.transform.position.x, 0, activeItem.transform.position.z);

            GameplayManager.Instance.dropSound.Play();
        }
        activeItem = null;
    }

    public void TryGiveItemToCutomer()
    {
        if (potentialCustomer != null && potentialCustomer.GetComponent<ItemPickerUpper>().canReceiveItem)
        { 
            potentialCustomer.GetComponent<ItemPickerUpper>().ReceiveItem(activeItem);
            activeItem = null;
            FindObjectOfType<CustomerSpawner>().RespawnNewCustomer(potentialCustomer.transform.parent.gameObject);
            potentialCustomer = null;
            GameplayManager.Instance.HandleFlowerDelivered();
        }
    }

    public void ReceiveItem(GameObject itemToRecieve)
    {
        itemToRecieve.transform.parent = this.transform;
        itemToRecieve.transform.position = positionToHoldItem.position;
        canReceiveItem = false;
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

            Debug.LogWarning("No more item to pick up");
        }

        if (other.gameObject.tag == "Customer")
        {
            potentialCustomer = null;
        }
    }
}
