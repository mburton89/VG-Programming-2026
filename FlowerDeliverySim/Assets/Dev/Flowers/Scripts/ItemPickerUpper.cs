using UnityEngine;

public class ItemPickerUpper : MonoBehaviour
{
    public GameObject potentialItemToPickUp;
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
            if (activeItem == null)
            {
                TryToPickUpItem();
            }
            else
            {
                DropItem();
            }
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
        activeItem.transform.SetParent(null);
        activeItem.transform.position = new Vector3(activeItem.transform.position.x, 0, activeItem.transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PickUpabbleItem>())
        {
            potentialItemToPickUp = other.gameObject;
            Debug.LogWarning("There's an item we can pick up -- Press Enter to pick it up");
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
    }
}
