using UnityEngine;
using TMPro;

public class Collector : MonoBehaviour
{
    [SerializeField] private int _crystalsToOpen = 4;
    [SerializeField] private Door _door;
    [SerializeField] private TMP_Text _crystalsText;

    private int _crystals = 0;

    public int Crystals => _crystals;
    public int CrystalsToOpen => _crystalsToOpen;
    public bool AllCollected => _crystals >= _crystalsToOpen;

    void Start()
    {
        UpdateText();
    }

    public void AddCrystal()
    {
        _crystals++;
        UpdateText();

        if (_crystals >= _crystalsToOpen)
        {
            if (_door != null) _door.Open();
            _crystalsText.text = "<color=green>Дверь открыта</color>";
        }
    }

    private void UpdateText()
    {
        _crystalsText.text = $"Кристаллы: {_crystals} / {_crystalsToOpen}";
    }
}