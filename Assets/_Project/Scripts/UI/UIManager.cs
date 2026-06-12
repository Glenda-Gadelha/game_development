using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Damage Feedback")]
    [SerializeField] private CanvasGroup damageFlash;
    [SerializeField] private float damageFlashDuration = 0.15f;
    [SerializeField] private float damageFadeSpeed = 6f;

    [Header("Jump Feedback")]
    [SerializeField] private CanvasGroup jumpPulse;
    [SerializeField] private float jumpPulseDuration = 0.08f;
    [SerializeField] private float jumpFadeSpeed = 12f;

    [Header("Collect Feedback")]
    [SerializeField] private CanvasGroup collectPulse;
    [SerializeField] private float collectPulseDuration = 0.12f;
    [SerializeField] private float collectFadeSpeed = 10f;

    private float damageTimer;
    private float jumpTimer;
    private float collectTimer;

    public void ConfigureFeedback(CanvasGroup configuredDamageFlash, CanvasGroup configuredJumpPulse, CanvasGroup configuredCollectPulse)
    {
        damageFlash = configuredDamageFlash;
        jumpPulse = configuredJumpPulse;
        collectPulse = configuredCollectPulse;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        UpdatePulse(damageFlash, ref damageTimer, damageFadeSpeed);
        UpdatePulse(jumpPulse, ref jumpTimer, jumpFadeSpeed);
        UpdatePulse(collectPulse, ref collectTimer, collectFadeSpeed);
    }

    public void TriggerDamageFlash()
    {
        ActivatePulse(damageFlash, ref damageTimer, damageFlashDuration);
    }

    public void TriggerJumpPulse()
    {
        ActivatePulse(jumpPulse, ref jumpTimer, jumpPulseDuration);
    }

    public void TriggerCollectPulse()
    {
        ActivatePulse(collectPulse, ref collectTimer, collectPulseDuration);
    }

    private static void ActivatePulse(CanvasGroup group, ref float timer, float duration)
    {
        if (group == null)
        {
            return;
        }

        timer = Mathf.Max(0.01f, duration);
        group.alpha = 1f;
    }

    private void UpdatePulse(CanvasGroup group, ref float timer, float fadeSpeed)
    {
        if (group == null)
        {
            return;
        }

        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            group.alpha = 1f;
            return;
        }

        group.alpha = Mathf.MoveTowards(group.alpha, 0f, fadeSpeed * Time.deltaTime);
    }
}
