
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class InventoryPickup : MonoBehaviour
{
    public InventoryManager inventoryManager;

    public string componentName;

    private XRGrabInteractable grabInteractable;
    private bool alreadyCollected;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
            grabInteractable.selectEntered.AddListener(OnPickedUp);
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnPickedUp);
    }

    private void OnPickedUp(SelectEnterEventArgs args)
    {
        if (alreadyCollected) return;

        alreadyCollected = true;

        inventoryManager.RegisterComponent(componentName);

        Debug.Log(componentName + " collected!");
    }
}
