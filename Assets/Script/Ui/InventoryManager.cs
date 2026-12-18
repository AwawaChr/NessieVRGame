
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Canvas")]
    public GameObject inventoryCanvas;

    [Header("Component Images")]
    public Image cuerpoImage;
    public Image lenteImage;
    public Image bateriaImage;

    [Header("Pending Sprites")]
    public Sprite cuerpoPendiente;
    public Sprite lentePendiente;
    public Sprite bateriaPendiente;

    [Header("Collected Sprites")]
    public Sprite cuerpoRecogido;
    public Sprite lenteRecogido;
    public Sprite bateriaRecogido;

    [Header("Progress")]
    public Slider progressSlider;
    public TMP_Text progressText;

    [Header("Camera Completion")]
    public UnityEvent onCameraCompleted = new UnityEvent();

    [Header("VR Input")]
    [SerializeField] private InputActionProperty inventoryAction;

    [Header("VR Positioning")]
    [SerializeField] private Transform mainCamera;
    [SerializeField] private float distanceFromPlayer = 1.6f;
    [SerializeField] private float verticalOffset = -0.1f;

    private bool cuerpoCollected = false;
    private bool lenteCollected = false;
    private bool bateriaCollected = false;
    private bool completionTriggered = false;

    private int collectedCount = 0;

    private void Start()
    {
        if (inventoryCanvas != null)
            inventoryCanvas.SetActive(false);

        UpdateInventory();
    }

    private void OnEnable()
    {
        if (inventoryAction.action != null)
        {
            inventoryAction.action.Enable();
            inventoryAction.action.performed += OnInventoryButtonPressed;
        }
    }

    private void OnDisable()
    {
        if (inventoryAction.action != null)
        {
            inventoryAction.action.performed -= OnInventoryButtonPressed;
        }
    }

    private void OnInventoryButtonPressed(InputAction.CallbackContext context)
    {
        // Prevent opening inventory while the game is paused.
        if (Time.timeScale < 0.5f)
            return;

        ToggleInventory();
    }

    public void RegisterComponent(string component)
    {
        switch (component)
        {
            case "Cuerpo":
                cuerpoCollected = true;
                break;

            case "Lente":
                lenteCollected = true;
                break;

            case "Bateria":
                bateriaCollected = true;
                break;

            default:
                Debug.LogWarning("Unknown component: " + component);
                return;
        }

        UpdateInventory();
    }

    private void UpdateInventory()
    {
        if (cuerpoImage != null)
            cuerpoImage.sprite = cuerpoCollected
                ? cuerpoRecogido : cuerpoPendiente;

        if (lenteImage != null)
            lenteImage.sprite = lenteCollected
                ? lenteRecogido : lentePendiente;

        if (bateriaImage != null)
            bateriaImage.sprite = bateriaCollected
                ? bateriaRecogido : bateriaPendiente;

        collectedCount =
            (cuerpoCollected ? 1 : 0) +
            (lenteCollected ? 1 : 0) +
            (bateriaCollected ? 1 : 0);

        if (progressSlider != null)
            progressSlider.value = collectedCount;

        if (progressText != null)
            progressText.text = collectedCount + "/3 piezas";

        if (collectedCount == 3 && !completionTriggered)
        {
            completionTriggered = true;

            Debug.Log("CAMERA COMPLETED!");

            onCameraCompleted.Invoke();
        }
    }

    public void ToggleInventory()
    {
        if (inventoryCanvas == null)
            return;

        if (!inventoryCanvas.activeSelf)
        {
            PositionInventoryInFrontOfPlayer();
            inventoryCanvas.SetActive(true);
        }
        else
        {
            inventoryCanvas.SetActive(false);
        }
    }

    private void PositionInventoryInFrontOfPlayer()
    {
        if (mainCamera == null || inventoryCanvas == null)
            return;

        Vector3 direction = new Vector3(
            mainCamera.forward.x,
            0f,
            mainCamera.forward.z
        ).normalized;

        if (direction.sqrMagnitude < 0.001f)
            direction = mainCamera.forward;

        Vector3 targetPosition =
            mainCamera.position + direction * distanceFromPlayer;

        targetPosition.y = mainCamera.position.y + verticalOffset;

        inventoryCanvas.transform.position = targetPosition;
        inventoryCanvas.transform.rotation =
            Quaternion.LookRotation(direction);
    }
}
