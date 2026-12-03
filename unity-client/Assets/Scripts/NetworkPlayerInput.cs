using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetworkPlayerInput : MonoBehaviour
{
    [SerializeField] private NetworkClient networkClient;
    [SerializeField] private GameController gameController;
    [SerializeField] private TMP_InputField messageInput;

    private const float SendInterval = 0.05f;

    private float _nextSendTime;
    private bool _sending;

    private async void Update()
    {
        if (!networkClient.IsConnected ||
            !gameController.IsJoined ||
            _sending)
        {
            return;
        }

        if (Time.unscaledTime < _nextSendTime)
        {
            return;
        }

        _nextSendTime = Time.unscaledTime + SendInterval;

        Vector2Int direction = ReadInput();

        var request = new MoveRequest
        {
            dx = direction.x,
            dy = direction.y
        };

        _sending = true;

        try
        {
            string json = JsonUtility.ToJson(request);

            await networkClient.SendAsync(json);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            _sending = false;
        }
    }

    private Vector2Int ReadInput()
    {
        if (!Application.isFocused ||
            messageInput.isFocused)
        {
            return Vector2Int.zero;
        }

        var keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return Vector2Int.zero;
        }

        Vector2Int direction = Vector2Int.zero;

        if (keyboard.upArrowKey.isPressed)
            direction.y++;

        if (keyboard.downArrowKey.isPressed)
            direction.y--;

        if (keyboard.rightArrowKey.isPressed)
            direction.x++;

        if (keyboard.leftArrowKey.isPressed)
            direction.x--;

        return direction;
    }
}