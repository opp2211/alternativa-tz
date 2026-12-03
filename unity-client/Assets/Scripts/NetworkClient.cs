
using System;
using System.Text;
using System.Threading.Tasks;
using NativeWebSocket;
using UnityEngine;

public class NetworkClient : MonoBehaviour
{
    private WebSocket _socket;

    public event Action Connected;
    public event Action<string> Disconnected;
    public event Action<string> MessageReceived;

    public bool IsConnected =>
        _socket != null &&
        _socket.State == WebSocketState.Open;

    public void Connect(string serverUrl)
    {
        if (_socket != null)
        {
            throw new InvalidOperationException(
                "Connection already exists"
            );
        }

        var socket = new WebSocket(serverUrl);

        _socket = socket;

        string lastError = null;

        socket.OnOpen += () =>
        {
            if (_socket != socket)
                return;

            Debug.Log("Connected to server");

            Connected?.Invoke();
        };

        socket.OnMessage += data =>
        {
            if (_socket != socket)
                return;

            string message = Encoding.UTF8.GetString(data);

            MessageReceived?.Invoke(message);
        };

        socket.OnError += error =>
        {
            if (_socket != socket)
                return;

            lastError = error;

            Debug.LogError($"WebSocket error: {error}");
        };

        socket.OnClose += code =>
        {
            FinishConnection(
                socket,
                lastError ?? $"Connection closed: {code}"
            );
        };

        _ = RunConnectionAsync(socket);
    }

    private async Task RunConnectionAsync(WebSocket socket)
    {
        try
        {
            await socket.Connect();
        }
        catch (Exception exception)
        {
            FinishConnection(socket, exception.Message);
        }
    }

    public async Task SendAsync(string message)
    {
        var socket = _socket;

        if (socket == null ||
            socket.State != WebSocketState.Open)
        {
            throw new InvalidOperationException(
                "WebSocket is not connected"
            );
        }

        await socket.SendText(message);
    }

    private void FinishConnection(
        WebSocket socket,
        string reason)
    {
        if (_socket != socket)
            return;

        _socket = null;

        Debug.Log($"Disconnected: {reason}");

        Disconnected?.Invoke(reason);
    }

    public void Disconnect(string reason)
    {
        var socket = _socket;

        if (socket == null)
            return;

        FinishConnection(socket, reason);

        try
        {
            socket.CancelConnection();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void OnDestroy()
    {
        var socket = _socket;

        _socket = null;

        try
        {
            socket?.CancelConnection();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
