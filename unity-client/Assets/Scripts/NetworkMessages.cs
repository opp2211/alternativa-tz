using System;

[Serializable]
public class JoinRequest
{
    public string type = "join";
    public string name;
}

[Serializable]
public class ServerMessage
{
    public string type;
    public int id;
    public string name;
    public string message;
    public string text;
    public PlayerState[] players;
}

[Serializable]
public class ChatRequest
{
    public string type = "chat";
    public string text;
}

[Serializable]
public class PlayerState
{
    public int id;
    public string name;
    public float x;
    public float y;
    public string color;
}

[Serializable]
public class MoveRequest
{
    public string type = "move";
    public int dx;
    public int dy;
}