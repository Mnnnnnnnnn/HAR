using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerController playerController;

    [Header("Status Bars")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Image manaBarFill;
    [SerializeField] private Image staminaBarFill;

    // Store RectTransforms for width-based updates
    private RectTransform healthBarRect;
    private RectTransform manaBarRect;
    private RectTransform staminaBarRect;
    private float barMaxWidth = 200f;

    [Header("Roll Cooldown UI")]
    [SerializeField] private Image rollCooldownIcon;
    [SerializeField] private Text rollCooldownText;
    [SerializeField] private CanvasGroup rollCooldownGroup;

    private void Start()
    {
        // Auto-find player references if not assigned
        if (playerStats == null || playerController == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                if (playerStats == null)
                    playerStats = player.GetComponent<PlayerStats>();
                if (playerController == null)
                    playerController = player.GetComponent<PlayerController>();
            }
        }

        // Create UI if not assigned (do this BEFORE subscribing to events)
        if (healthBarFill == null || manaBarFill == null || staminaBarFill == null)
        {
            CreateStatusBarsUI();
            Debug.Log("Status bars UI created");
        }

        if (rollCooldownIcon == null || rollCooldownText == null)
        {
            CreateRollCooldownUI();
            Debug.Log("Roll cooldown UI created");
        }

        // Subscribe to player stats events AFTER UI is created
        if (playerStats != null)
        {
            playerStats.OnHealthChanged += UpdateHealthBar;
            playerStats.OnManaChanged += UpdateManaBar;
            playerStats.OnStaminaChanged += UpdateStaminaBar;
            Debug.Log("Subscribed to PlayerStats events");

            // Force initial update
            UpdateHealthBar(playerStats.CurrentHealth, playerStats.MaxHealth);
            UpdateManaBar(playerStats.CurrentMana, playerStats.MaxMana);
            UpdateStaminaBar(playerStats.CurrentStamina, playerStats.MaxStamina);
        }
        else
        {
            Debug.LogWarning("PlayerStats not found!");
        }

        // Subscribe to roll cooldown event
        if (playerController != null)
        {
            playerController.OnRollCooldownUpdate += UpdateRollCooldown;
            Debug.Log("Subscribed to PlayerController events");
        }
        else
        {
            Debug.LogWarning("PlayerController not found!");
        }
    }

    private void Update()
    {
        // Update roll cooldown display
        if (playerController != null)
        {
            if (playerController.IsRollOnCooldown)
            {
                UpdateRollCooldown(playerController.RollCooldownRemaining);
            }
            else
            {
                // Roll is ready
                if (rollCooldownGroup != null)
                {
                    rollCooldownGroup.alpha = 1f;
                }
                if (rollCooldownText != null)
                {
                    rollCooldownText.text = "";
                }
            }
        }
    }

    private void UpdateHealthBar(float current, float max)
    {
        if (healthBarRect != null)
        {
            float width = (current / max) * barMaxWidth;
            healthBarRect.sizeDelta = new Vector2(width, 0);
        }
    }

    private void UpdateManaBar(float current, float max)
    {
        if (manaBarRect != null)
        {
            float width = (current / max) * barMaxWidth;
            manaBarRect.sizeDelta = new Vector2(width, 0);
        }
    }

    private void UpdateStaminaBar(float current, float max)
    {
        if (staminaBarRect != null)
        {
            float width = (current / max) * barMaxWidth;
            staminaBarRect.sizeDelta = new Vector2(width, 0);
        }
    }

    private void UpdateRollCooldown(float remainingTime)
    {
        if (rollCooldownGroup != null)
        {
            // Make icon semi-transparent during cooldown
            rollCooldownGroup.alpha = 0.5f;
        }

        if (rollCooldownText != null)
        {
            rollCooldownText.text = remainingTime.ToString("F1");
        }
    }

    private void CreateStatusBarsUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        // Create status bars container
        GameObject statusBarsContainer = new GameObject("StatusBars");
        RectTransform containerRect = statusBarsContainer.AddComponent<RectTransform>();
        statusBarsContainer.transform.SetParent(canvas.transform, false);

        // Position at top-left
        containerRect.anchorMin = new Vector2(0, 1);
        containerRect.anchorMax = new Vector2(0, 1);
        containerRect.pivot = new Vector2(0, 1);
        containerRect.anchoredPosition = new Vector2(20, -20);
        containerRect.sizeDelta = new Vector2(200, 60);

        // Create three status bars and store their RectTransforms
        healthBarFill = CreateStatusBar(containerRect, "HealthBar", new Color(0.8f, 0.1f, 0.1f), 0, out healthBarRect);
        manaBarFill = CreateStatusBar(containerRect, "ManaBar", new Color(0.1f, 0.3f, 0.9f), 1, out manaBarRect);
        staminaBarFill = CreateStatusBar(containerRect, "StaminaBar", new Color(1f, 0.6f, 0f), 2, out staminaBarRect);
    }

    private Image CreateStatusBar(RectTransform parent, string name, Color color, int index, out RectTransform fillRect)
    {
        // Background
        GameObject bgObj = new GameObject(name + "_BG");
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgObj.transform.SetParent(parent, false);
        bgRect.anchorMin = new Vector2(0, 1);
        bgRect.anchorMax = new Vector2(1, 1);
        bgRect.pivot = new Vector2(0, 1);
        bgRect.anchoredPosition = new Vector2(0, -index * 20);
        bgRect.sizeDelta = new Vector2(0, 18);

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        // Fill
        GameObject fillObj = new GameObject(name + "_Fill");
        fillRect = fillObj.AddComponent<RectTransform>();
        fillObj.transform.SetParent(bgRect, false);
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(0, 1);  // Changed: only stretch vertically
        fillRect.pivot = new Vector2(0, 0.5f);
        fillRect.anchoredPosition = Vector2.zero;
        fillRect.sizeDelta = new Vector2(barMaxWidth, 0);  // Set initial width

        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.color = color;
        // Don't use Filled type, just use Simple
        fillImage.type = Image.Type.Simple;

        return fillImage;
    }

    private void CreateRollCooldownUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        // Create roll cooldown container
        GameObject rollCDContainer = new GameObject("RollCooldown");
        RectTransform containerRect = rollCDContainer.AddComponent<RectTransform>();
        rollCDContainer.transform.SetParent(canvas.transform, false);

        // Position at bottom-right
        containerRect.anchorMin = new Vector2(1, 0);
        containerRect.anchorMax = new Vector2(1, 0);
        containerRect.pivot = new Vector2(1, 0);
        containerRect.anchoredPosition = new Vector2(-20, 20);
        containerRect.sizeDelta = new Vector2(60, 60);

        // Add canvas group for alpha control
        rollCooldownGroup = rollCDContainer.AddComponent<CanvasGroup>();

        // Background circle
        GameObject bgObj = new GameObject("Background");
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgObj.transform.SetParent(containerRect, false);
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        rollCooldownIcon = bgObj.AddComponent<Image>();
        rollCooldownIcon.color = new Color(0.3f, 0.3f, 0.3f, 0.8f);

        // Cooldown text
        GameObject textObj = new GameObject("CooldownText");
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textObj.transform.SetParent(containerRect, false);
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        rollCooldownText = textObj.AddComponent<Text>();
        rollCooldownText.alignment = TextAnchor.MiddleCenter;
        rollCooldownText.fontSize = 24;
        rollCooldownText.color = Color.white;
        rollCooldownText.fontStyle = FontStyle.Bold;
        rollCooldownText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= UpdateHealthBar;
            playerStats.OnManaChanged -= UpdateManaBar;
            playerStats.OnStaminaChanged -= UpdateStaminaBar;
        }

        if (playerController != null)
        {
            playerController.OnRollCooldownUpdate -= UpdateRollCooldown;
        }
    }
}
