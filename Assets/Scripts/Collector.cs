using UnityEngine;

public class Collector : MonoBehaviour
{
    [SerializeField] private int _crystalsToOpen = 3;
    [SerializeField] private Door _door;

    private int _crystals = 0;

    void Start()
    {
        if (_door == null)
        {
            _door = FindObjectOfType<Door>();
        }
    }

    public void AddCrystal()
    {
        _crystals++;
        Debug.Log($"Кристаллов собрано: {_crystals} из {_crystalsToOpen}");

        if (_crystals >= _crystalsToOpen)
        {
            if (_door != null)
            {
                _door.Open();
            }
            else
            {
                Debug.LogError("Дверь не найдена на сцене!");
            }
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 36;
        style.normal.textColor = Color.white;
        style.fontStyle = FontStyle.Bold;

        GUI.Label(new Rect(20, 20, 400, 100), $"Кристаллы: {_crystals} / {_crystalsToOpen}", style);
    }
}