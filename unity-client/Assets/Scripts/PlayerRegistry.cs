using System.Collections.Generic;
using UnityEngine;

public class PlayerRegistry : MonoBehaviour
{
    [SerializeField] private PlayerView playerPrefab;

    private readonly Dictionary<int, PlayerView> _players
        = new Dictionary<int, PlayerView>();

    public void ApplySnapshot(PlayerState[] states)
    {
        //Debug.Log($"Snapshot received. Players: {states.Length}");
        
        
        var activeIds = new HashSet<int>();

        foreach (PlayerState state in states)
        {
            activeIds.Add(state.id);

            if (!_players.TryGetValue(
                    state.id, out PlayerView view))
            {
                view = Instantiate(playerPrefab);
                Debug.Log(
                    $"Created: {view.gameObject.name}, " +
                    $"Active: {view.gameObject.activeInHierarchy}, " +
                    $"Position: {view.transform.position}"
                );
                _players.Add(state.id, view);

                view.SetPlayerName(state.name);

                if (ColorUtility.TryParseHtmlString(
                        state.color, out Color color))
                {
                    view.GetComponent<SpriteRenderer>()
                        .color = color;
                }
            }

            view.SetTargetPosition(
                new Vector3(state.x, state.y, 0f)
            );
        }

        var removedIds = new List<int>();

        foreach (var entry in _players)
        {
            if (!activeIds.Contains(entry.Key))
            {
                Debug.LogWarning($"Player removed: {entry.Key}");
                
                Destroy(entry.Value.gameObject);
                removedIds.Add(entry.Key);
            }
        }

        foreach (int id in removedIds)
        {
            _players.Remove(id);
        }
    }

    public void ShowMessage(int id, string message)
    {
        if (_players.TryGetValue(id, out PlayerView view))
        {
            view.ShowMessage(message);
        }
    }
    
    public void Clear()
    {
        foreach (PlayerView view in _players.Values)
        {
            Destroy(view.gameObject);
        }

        _players.Clear();
    }
}