
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class InventoryPickup : MonoBehaviour
{
    [Header("Inventory")]
    public InventoryManager inventoryManager;

    [Tooltip("Use: Cuerpo, Lente or Bateria")]
    public string componentName;

    private XRGrabInteractable grabInteractable;
    private bool alreadyCollected = false;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable == null)
        {
            Debug.LogError(
                "XRGrabInteractable missing on " + gameObject.name
            );
        }
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnPickedUp);
        }
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnPickedUp);
        }
    }

    private void OnPickedUp(SelectEnterEventArgs args)
    {
        if (alreadyCollected)
            return;

        alreadyCollected = true;

        if (inventoryManager != null)
        {
            inventoryManager.RegisterComponent(componentName);
        }
        else
        {
            Debug.LogError("InventoryManager is not assigned!");
        }

        Debug.Log(componentName + " collected!");

        // Remove the collected object from the scene.
        Destroy(gameObject);
    }
}
