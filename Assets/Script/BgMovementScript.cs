using UnityEngine;

public class BgMovementScript : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _cloudA;
    [SerializeField] private SpriteRenderer _cloudB;
    [SerializeField] private Camera _targetCamera;
    [SerializeField] private float _scrollSpeed = 1.5f;

    private float cloudWidth;

    private void Awake() {
        if (_targetCamera == null)
        {
            _targetCamera = Camera.main;
        }

        cloudWidth = _cloudA.bounds.size.x;
        _cloudB.transform.position = new Vector3(
            _cloudA.transform.position.x + cloudWidth,
            _cloudA.transform.position.y,
            _cloudA.transform.position.z
        );
    }

    private void Update()
    {
        float step = _scrollSpeed * Time.deltaTime;
        _cloudA.transform.position += Vector3.left * step;
        _cloudB.transform.position += Vector3.left * step;

        WrapIfOffScreen(_cloudA, _cloudB);
        WrapIfOffScreen(_cloudB, _cloudA);
    }

    private void WrapIfOffScreen(SpriteRenderer current, SpriteRenderer other) {
        float camHalfWidth = _targetCamera.orthographicSize * _targetCamera.aspect;
        float camLeftEdge = _targetCamera.transform.position.x - camHalfWidth;
        float currentRightEdge = current.transform.position.x + (cloudWidth * 0.5f);

        if (currentRightEdge < camLeftEdge - 0.1f) {
            float newX = other.transform.position.x + cloudWidth;
            current.transform.position = new Vector3(
                newX,
                current.transform.position.y,
                current.transform.position.z
            );
        }
    }
}
