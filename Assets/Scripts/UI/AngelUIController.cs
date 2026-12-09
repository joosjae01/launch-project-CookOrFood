using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AngelUIController : MonoBehaviour
{
    [SerializeField] private SlotMachine _slotMacihne;
    [SerializeField] private Button _healthButton;
    [SerializeField] private Button[] _slotButton;
    [SerializeField] private Image[] _slotImage;
    [SerializeField] private TextMeshPro[] _slotName;

    private List<EnhanceBase> _tempTable = new();

    private void OnEnable() => SetSlot();
    private void OnDisable() => UnbindEvents();

    private void SetSlot()
    {
        _tempTable.Clear();
        _tempTable = _slotMacihne.RollAngel(_slotButton.Length);

        for(int i = 0;  i < _tempTable.Count; i++)
        {
            _slotButton[i].onClick.AddListener(() => EnhanceManager.Instance.ApplyEnhance(_tempTable[i]));
            _slotImage[i].sprite = _tempTable[i].EnhanceImage;
        }
    }

    private void UnbindEvents()
    {
        foreach(Button button in _slotButton)
        {
            button.onClick.RemoveAllListeners();
        }
    }
}
