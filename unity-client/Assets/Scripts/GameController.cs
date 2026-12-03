using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject chatPanel;

    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button loginButton;
    
    [SerializeField] private TMP_InputField messageInput;
    [SerializeField] private Button sendButton;
    [SerializeField] private TMP_Text chatHistory;

    [SerializeField] private ScrollRect chatScrollRect;
    
    [SerializeField] private NetworkClient networkClient;
    
    [SerializeField] private PlayerRegistry playerRegistry;
    
    [SerializeField] private TMP_Text statusText;

    [SerializeField] private string serverUrl =
        "ws://127.0.0.1:8080/game";

    private string _pendingName;
    private float _loginDeadline;
    private int _loginAttempt;

    private int _playerId;
    private bool _loginPending;
    
    private string _playerName;
    private bool _chatSending;
    
    public bool IsJoined => _playerId != 0;
    
    private void Awake()
    {
        loginPanel.SetActive(true);
        chatPanel.SetActive(false);
        
        chatHistory.text = string.Empty;
    }
    
    private void Update()
    {
        if (_loginPending &&
            Time.unscaledTime >= _loginDeadline)
        {
            networkClient.Disconnect("Connection timeout");
        }
    }
    
    private void OnEnable()
    {
        loginButton.onClick.AddListener(Login);
        sendButton.onClick.AddListener(SendChatMessage);

        messageInput.onSubmit.AddListener(SendChatMessage);

        messageInput.onValueChanged.AddListener(UpdateSendButtonState);
        UpdateSendButtonState(messageInput.text);
        
        networkClient.MessageReceived += OnServerMessage;
        
        networkClient.Connected += OnConnected;
        networkClient.Disconnected += OnDisconnected;
    }

    private void OnDisable()
    {
        loginButton.onClick.RemoveListener(Login);
        sendButton.onClick.RemoveListener(SendChatMessage);

        messageInput.onSubmit.RemoveListener(SendChatMessage);

        messageInput.onValueChanged.RemoveListener(UpdateSendButtonState);
        
        networkClient.MessageReceived -= OnServerMessage;
        
        networkClient.Connected -= OnConnected;
        networkClient.Disconnected -= OnDisconnected;
    }
    
    private void Login()
    {
        if (_loginPending || IsJoined)
        {
            return;
        }

        string enteredName = nameInput.text.Trim();

        if (string.IsNullOrWhiteSpace(enteredName))
        {
            statusText.text = "Name cannot be empty";
            return;
        }

        if (enteredName.Length > 20)
        {
            statusText.text = "Name is too long";
            return;
        }

        _pendingName = enteredName;
        _loginPending = true;
        _loginAttempt++;

        _loginDeadline = Time.unscaledTime + 10f;

        loginButton.interactable = false;

        statusText.text = "Connecting to server...";

        try
        {
            networkClient.Connect(serverUrl);
        }
        catch (Exception exception)
        {
            OnDisconnected(exception.Message);
        }
    }
    
    private void SendChatMessage()
    {
        SendChatMessage(messageInput.text);
    }

    private async void SendChatMessage(string enteredMessage)
    {
        if (_chatSending || _playerId == 0)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(enteredMessage))
        {
            messageInput.ActivateInputField();
            return;
        }

        var request = new ChatRequest
        {
            text = enteredMessage.Trim()
        };

        string json = JsonUtility.ToJson(request);

        _chatSending = true;

        try
        {
            await networkClient.SendAsync(json);

            if (messageInput.text == enteredMessage)
            {
                messageInput.text = string.Empty;
            }

            messageInput.ActivateInputField();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            _chatSending = false;
        }
    }
    
    private void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();

        chatScrollRect.verticalNormalizedPosition = 0f;
    }
    
    private void UpdateSendButtonState(string text)
    {
        sendButton.interactable =
            !string.IsNullOrWhiteSpace(text);
    }
    
    
    private void OnServerMessage(string json)
    {
        ServerMessage response;

        try
        {
            response = JsonUtility.FromJson<ServerMessage>(json);
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning(
                $"Invalid server message: {exception.Message}"
            );

            return;
        }

        if (response == null)
            return;

        switch (response.type)
        {
            case "joined":
                if (!_loginPending)
                    return;

                _playerId = response.id;
                _playerName = response.name;
                _loginPending = false;

                statusText.text = string.Empty;

                loginPanel.SetActive(false);
                chatPanel.SetActive(true);

                break;

            case "snapshot":
                if (IsJoined && response.players != null)
                {
                    playerRegistry.ApplySnapshot(
                        response.players
                    );
                }

                break;

            case "chat":
                if (!IsJoined)
                    return;

                chatHistory.text +=
                    $"{response.name}: {response.text}\n";

                playerRegistry.ShowMessage(
                    response.id,
                    response.text
                );

                ScrollToBottom();

                break;

            case "error":
                if (_loginPending)
                {
                    networkClient.Disconnect(
                        response.message
                    );
                }
                else
                {
                    Debug.LogWarning(response.message);
                }

                break;
        }
    }

    
    private async void OnConnected()
    {
        if (!_loginPending)
            return;

        int attempt = _loginAttempt;

        statusText.text = "Joining game...";

        var request = new JoinRequest
        {
            name = _pendingName
        };

        try
        {
            await networkClient.SendAsync(
                JsonUtility.ToJson(request)
            );
        }
        catch (Exception exception)
        {
            if (attempt == _loginAttempt && _loginPending)
            {
                networkClient.Disconnect(exception.Message);
            }
        }
    }
    
    private void OnDisconnected(string reason)
    {
        _loginAttempt++;
        _playerId = 0;
        _playerName = null;
        _loginPending = false;
        _pendingName = null;

        playerRegistry.Clear();

        chatHistory.text = string.Empty;
        messageInput.text = string.Empty;

        chatPanel.SetActive(false);
        loginPanel.SetActive(true);

        loginButton.interactable = true;

        statusText.text = reason;
    }
}
