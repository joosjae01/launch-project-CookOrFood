using System.Collections.Generic;
using System.Collections.Specialized;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AngelUIController : MonoBehaviour
{
    [SerializeField] private SlotMachine _slotMacihne;
    [SerializeField] private Button _healthButton;
    [SerializeField] private int _healAmount;
    [SerializeField] private Button[] _slotButton;
    [SerializeField] private Image[] _slotImage;
    [SerializeField] private TextMeshProUGUI[] _slotName;

    private List<EnhanceBase> _tempTable = new();

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        SetSlot();
        SetHealth(_healAmount);
    }
    private void OnDisable()
    {
        UnbindEvents();
        Notify();
    }

    private void SetHealth(int amount)
    {
        _healthButton.onClick.AddListener(() =>
        {
            ServiceLocator.Get<PlayerData>().CurrentHealth.Value += amount;
            ServiceLocator.Get<IGameService>().Resume();
            gameObject.SetActive(false);
        });
    }

    private void SetSlot()
    {
        ServiceLocator.Get<IGameService>().Pause();
        _tempTable.Clear();
        _tempTable = _slotMacihne.RollAngel(_slotButton.Length);

        for(int i = 0;  i < _tempTable.Count; i++)
        {
            int temp = i;
            _slotButton[i].onClick.AddListener(() =>
            {
                EnhanceManager.Instance.ApplyEnhance(_tempTable[temp]);
                ServiceLocator.Get<IGameService>().Resume();
                gameObject.SetActive(false);
            });
            _slotImage[i].sprite = _tempTable[i].EnhanceImage;
            _slotName[i].text = _tempTable[i].Name;
        }
    }

    private void UnbindEvents()
    {
        _healthButton.onClick.RemoveAllListeners();

        foreach(Button button in _slotButton)
        {
            button.onClick.RemoveAllListeners();
        }
    }

    private void Notify()
    {
        StageManager.Instance.OnAngelExited?.Invoke();
    }
}
