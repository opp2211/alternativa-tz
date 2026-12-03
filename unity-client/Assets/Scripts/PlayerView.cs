using TMPro;
using UnityEngine;
using System.Collections;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private TMP_Text messageLabel;
    [SerializeField] private GameObject chatBubble;

    [SerializeField] private float messageDuration = 5f;
    
    [SerializeField] private float positionSmoothing = 20f;

    private Vector3 _targetPosition;
    private bool _hasTargetPosition;

    private Coroutine _hideMessageCoroutine;

    private void Awake()
    {
        nameLabel.text = string.Empty;
        chatBubble.SetActive(false);
    }
    
    private void Update()
    {
        if (!_hasTargetPosition)
        {
            return;
        }

        float t = 1f - Mathf.Exp(
            -positionSmoothing * Time.deltaTime
        );

        transform.position = Vector3.Lerp(
            transform.position,
            _targetPosition,
            t
        );
    }
    
    public void SetTargetPosition(Vector3 position)
    {
        _targetPosition = position;

        if (!_hasTargetPosition)
        {
            transform.position = position;
            _hasTargetPosition = true;
        }
    }

    public void SetPlayerName(string playerName)
    {
        nameLabel.text = playerName;
    }

    public void ShowMessage(string message)
    {
        if (_hideMessageCoroutine != null)
        {
            StopCoroutine(_hideMessageCoroutine);
        }
        
        
        messageLabel.text = message;
        chatBubble.SetActive(true);
        
        _hideMessageCoroutine = StartCoroutine(HideMessageAfterDelay());
    }

    private IEnumerator HideMessageAfterDelay()
    {
        yield return new WaitForSeconds(messageDuration);

        chatBubble.SetActive(false);
        
        _hideMessageCoroutine = null;
    }

    private void OnDisable()
    {
        if (_hideMessageCoroutine != null)
        {
            StopCoroutine(_hideMessageCoroutine);
            _hideMessageCoroutine = null;
        }

        chatBubble.SetActive(false);
    }
}