using UnityEngine;
using UnityEngine.InputSystem;

public class FlashLight : MonoBehaviour
{
    [Header ("References")]
    [SerializeField] private InputActionReference flashLight;

    [Header ("Light")]
    [SerializeField] private GameObject lightObject;
    [SerializeField] private Transform linterna;
    [SerializeField] private GameObject detectionArea;
    [SerializeField] private GameObject environmentLightObject;

    [Header("Energy")]
    [SerializeField] private FlashLightEnergy energy;

    [Header("Sounds")]
    [SerializeField] private AudioSource flashlightSource;
    [SerializeField] private AudioClip turnOn;
    [SerializeField] private AudioClip turnOff;

    private Movement move;
    private bool inUse = false;

    public bool IsOn => inUse && energy.HasEnergy();

    private void Awake()
    {
        move = GetComponent<Movement>();
    }

    private void Update()
    {
        LightDirection();

        bool canUse = inUse && energy.CanUse();

        lightObject.SetActive(canUse);
        environmentLightObject.SetActive(canUse);
        detectionArea.SetActive(canUse);

        if (canUse)
        {
            bool hasEnergy = energy.UseEnergy();

            if(!hasEnergy) inUse = false;
        }
            
        else if (!inUse)
            energy.RechargeEnergy();
    }

    private void OnEnable()
    {
        flashLight.action.performed += LightManagerOn;
        flashLight.action.canceled += LightManagerOff;
    }

    private void OnDisable()
    {
        flashLight.action.performed -= LightManagerOn;
        flashLight.action.canceled -= LightManagerOff;
    }

    private void LightDirection()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 direction = (Vector2)mouseWorldPosition - (Vector2)linterna.position;

        float angle = Vector2.SignedAngle(Vector2.up, direction);

        linterna.rotation = Quaternion.Euler(0, 0, angle);

        detectionArea.transform.rotation = linterna.rotation;
    }

    private void LightManagerOn(InputAction.CallbackContext context)
    {
        if (energy.CanUse())
        {
            inUse = true;
            flashlightSource.PlayOneShot(turnOn);
        }
            
    }

    private void LightManagerOff(InputAction.CallbackContext context)
    {
        if (inUse)
        {
            inUse = false;
            energy.LightOff();
            flashlightSource.PlayOneShot(turnOff);
        }
    }
}
