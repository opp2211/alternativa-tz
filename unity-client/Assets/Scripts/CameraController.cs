using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [SerializeField] private GameMap gameMap;

    private Camera _camera;

    private int _lastScreenWidth;
    private int _lastScreenHeight;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void Start()
    {
        FitToMap();
    }

    private void Update()
    {
        if (Screen.width != _lastScreenWidth ||
            Screen.height != _lastScreenHeight)
        {
            FitToMap();
        }
    }

    public void FitToMap()
    {
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        _camera.orthographic = true;
        _camera.orthographicSize = gameMap.Height / 2f;

        Vector3 position = transform.position;

        position.x = gameMap.Center.x;
        position.y = gameMap.Center.y;

        transform.position = position;

        float mapAspect = gameMap.Width / gameMap.Height;

        float screenAspect =
            (float)Screen.width / Screen.height;

        if (screenAspect > mapAspect)
        {
            float viewportWidth = mapAspect / screenAspect;
            float offsetX = (1f - viewportWidth) / 2f;

            _camera.rect = new Rect(
                offsetX, 0f, viewportWidth, 1f
            );
        }
        else
        {
            float viewportHeight = screenAspect / mapAspect;
            float offsetY = (1f - viewportHeight) / 2f;

            _camera.rect = new Rect(
                0f, offsetY, 1f, viewportHeight
            );
        }

        _camera.aspect = mapAspect;
    }
}