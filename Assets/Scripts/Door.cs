using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private float _openDistance = 2f;
    [SerializeField] private float _speed = 2f;

    private bool _isOpening = false;
    private Vector3 _closedPosition;
    private Vector3 _openPosition;

    void Start()
    {
        _closedPosition = transform.position;
        _openPosition = _closedPosition + new Vector3(0, -_openDistance, 0);
    }

    void Update()
    {
        if (_isOpening)
        {
            transform.position = Vector3.MoveTowards(transform.position, _openPosition, _speed * Time.deltaTime);
        }
    }

    [ContextMenu("Открыть дверь")]
    public void Open()
    {
        _isOpening = true;
        Debug.Log("Дверь открывается!");
    }
}