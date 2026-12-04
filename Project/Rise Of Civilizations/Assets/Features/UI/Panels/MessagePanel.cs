using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MessagePanel : MonoBehaviour
{
    public static MessagePanel Instance { get; private set; }

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI message_text;
    [SerializeField] private Image panel_background; // Assign the panel's background image in the Inspector

    [Header("Turn Integration")]
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private float turnBannerDuration = 3f;
    // array for game tips
    private readonly string[] game_tips = {
        "Use keys WASD to move the camera", 
        "Click a unit to see movement range and attackable nodes",
        "Click a yellow square to move a unit",
        "Click a red square to attack with a unit",
        "Attack rocks and wood to collect resources!",
        "Click on the starter house to create new units",
        "Swipe up to zoom in, Swipe down to zoom out!"
    };

    private Coroutine activeMessageRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        SayingHello();
    }

    // Display welcome message as soon as the game starts
    public void SayingHello()
    {
        StartManagedRoutine(DisplayMessageRoutine("Welcome :)!", 5f, () => {
            // Automatically start continuous game tips after welcome message finishes
            ClosePanel();
            PopUpMessages();
        }));
    }

    // Display game tips continuously in a loop throughout the game
    public void PopUpMessages()
    {
        StartManagedRoutine(DisplayContinuousGameTipsRoutine());
    }

    private IEnumerator DisplayContinuousGameTipsRoutine()
    {
        int index = 0;
        while (true) // Infinite loop to keep tips playing continuously across game turns
        {
            if (message_text != null)
            {
                SetPanelVisible(true);
                message_text.text = game_tips[index];
            }
            else
            {
                Debug.LogWarning("MessagePanel: message_text is not assigned in the Inspector!");
            }

            yield return new WaitForSeconds(10f);

            // Close panel briefly between tips
            ClosePanel();
            yield return new WaitForSeconds(10f);

            index = (index + 1) % game_tips.Length; // Loop back to 0 when reaching the end
        }
    }

    // Display error message based on resources missing (takes over control immediately)
    public void Missing_Resources_Error(ResourceType resource_type)
    {
        string errorMsg = "";
        if (resource_type == ResourceType.Rocks)
        {
            errorMsg = "Oops! You need to collect more rocks";
        } 
        else if (resource_type == ResourceType.Wood)
        {
            errorMsg = "Oops! You need to collect more wood";
        } 
        else 
        {
            Debug.LogWarning("MessagePanel: unknown resource type");
            return;
        }

        StartManagedRoutine(DisplayMessageRoutine(errorMsg, 10f, () => {
            // Resume continuous game tips after error message finishes
            PopUpMessages();
        }));
    }

    // Display error message when trying to delete a non-existing unit (takes over control immediately)
    public void Missing_Unit_Error()
    {
        StartManagedRoutine(DisplayMessageRoutine("Oops! No unit to delete 0_0", 10f, () => {
            // Resume continuous game tips after error message finishes
            PopUpMessages();
        }));
    }

    // Helper to stop previous overlapping coroutines so messages don't glitch out
    private void StartManagedRoutine(IEnumerator routine)
    {
        if (activeMessageRoutine != null)
        {
            StopCoroutine(activeMessageRoutine);
        }
        
        // Ensure GameObject is active so StartCoroutine never fails
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        
        activeMessageRoutine = StartCoroutine(routine);
    }

    // Helper coroutine to show a message for a set duration with an optional callback when finished
    private IEnumerator DisplayMessageRoutine(string message, float delay, System.Action onComplete = null)
    {
        if (message_text != null)
        {
            SetPanelVisible(true);
            message_text.text = message;
        }
        else
        {
            Debug.LogWarning("MessagePanel: message_text is not assigned in the Inspector!");
        }

        yield return new WaitForSeconds(delay);
        ClosePanel();

        onComplete?.Invoke();
    }

    private void SetPanelVisible(bool visible)
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        
        // Grab the Image component directly on this GameObject
        Image panelImage = GetComponent<Image>();
        if (panelImage != null)
        {
            Color color = panelImage.color;
            color.a = visible ? 1f : 0f;
            panelImage.color = color;
        }
    }

    // Helper function to close the panel and make the background invisible/transparent
    public void ClosePanel()
    {
        if (message_text != null)
        {
            message_text.text = string.Empty;
        }

        // Grab the Image component directly on this GameObject and make its alpha 0
        Image panelImage = GetComponent<Image>();
        if (panelImage != null)
        {
            Color color = panelImage.color;
            color.a = 0f; // Makes the background image fully transparent/invisible
            panelImage.color = color;
        }
    }

    private void OnEnable()
    {
        if (turnManager == null)
            turnManager = FindAnyObjectByType<TurnManager>();

        if (turnManager != null)
        {
            turnManager.OnTurnStarted += HandleTurnStarted;
            turnManager.OnMatchEnded += HandleMatchEnded;
        }
    }

    private void OnDisable()
    {
        if (turnManager != null)
        {
            turnManager.OnTurnStarted -= HandleTurnStarted;
            turnManager.OnMatchEnded -= HandleMatchEnded;
        }
    }

    private void HandleTurnStarted(int activePlayerId, int turnNumber)
    {
        Player player = PlayerManager.GetPlayerByID(activePlayerId);
        string playerName = player != null ? player.getUsername() : $"PLAYER {activePlayerId}";
        ShowTurnBanner(playerName);
    }

    private void HandleMatchEnded(int winnerPlayerId)
    {
        Player winner = PlayerManager.GetPlayerByID(winnerPlayerId);
        string winnerName = winner != null ? winner.getUsername() : $"PLAYER {winnerPlayerId}";
        ShowVictoryMessage(winnerName);
    }

    public void ShowTurnBanner(string playerName)
    {
        StartManagedRoutine(DisplayMessageRoutine(
            $"{playerName}'S TURN",
            turnBannerDuration,
            () => PopUpMessages()
        ));
    }

    public void ShowVictoryMessage(string winnerName)
    {
        if (activeMessageRoutine != null)
        {
            StopCoroutine(activeMessageRoutine);
            activeMessageRoutine = null;
        }

        SetPanelVisible(true);
        if (message_text != null)
        {
            message_text.text = $"{winnerName} Wins!";
        }
    }
}