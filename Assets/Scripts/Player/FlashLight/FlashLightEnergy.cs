using UnityEngine;
using UnityEngine.UI;

public class FlashLightEnergy : MonoBehaviour
{
    [Header("Charge")]
    [SerializeField] private float maxEnergy = 150f;
    [SerializeField] private float usage = 15f;
    [SerializeField] private float recharge = 10f;

    [Header("Cooldown")]
    [SerializeField] private float cooldownOff;
    [SerializeField] private float cooldownEmpty;

    [Header("Warning")]
    [SerializeField] private float lowEnergy;
    [SerializeField] private float blinkSpeed;
    [SerializeField] private Color normalColor = Color.yellow;
    [SerializeField] private Color warningColor = Color.red;
     

    [Header("UI")]
    [SerializeField] private Image energyBar;

    private float currentEnergy;
    private float cooldownTimer;
    private bool isOnCooldown;


    private void Awake()
    {
        currentEnergy = maxEnergy;
        energyBar.fillAmount = 1f;
    }

    private void Update()
    {
        UpdateBar();

        Cooldown();
    }

    private void UpdateBar()
    {
        float fillAmount = currentEnergy / maxEnergy;
        energyBar.fillAmount = Mathf.Lerp(energyBar.fillAmount, fillAmount, Time.deltaTime * 2.5f);

        if (fillAmount <= lowEnergy)
        {
            float blink = Mathf.PingPong(Time.time * blinkSpeed, 1f);

            energyBar.color = Color.Lerp(normalColor, warningColor, blink);
        }
        else energyBar.color = normalColor;
    }

    public bool HasEnergy()
    {
        return currentEnergy > 0;
    }

    public bool CanUse()
    {
        return HasEnergy() && !isOnCooldown;
    }

    public bool UseEnergy()
    {
        currentEnergy -= usage * Time.deltaTime;
        ClampEnergy();

        if (!HasEnergy())
        {
            StartCooldown(cooldownEmpty);
            return false;
        }

        return true;
    }

    private void Cooldown()
    {
        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;

            if( cooldownTimer <= 0 )
                isOnCooldown = false;
        }
    }

    public void RechargeEnergy()
    {
        currentEnergy += recharge * Time.deltaTime;
        ClampEnergy();
    }

    public void LightOff()
    {
        StartCooldown(cooldownOff);
    }

    private void StartCooldown(float duration)
    {
        isOnCooldown = true;
        cooldownTimer = duration;
    }

    private void ClampEnergy()
    {
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
    }

    
    

  
}
