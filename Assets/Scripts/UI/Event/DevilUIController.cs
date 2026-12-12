using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DevilUIController : MonoBehaviour
{
    [Range(0.0f, 1.0f)][Header("최대 체력 비율")][SerializeField] private float _healthRange;
    [Header("강화 슬롯")][SerializeField] private Button[] _slotButtons;
    [Header("강화 아이콘")][SerializeField] private Image[] _slotSprites;
    [Header("강화명")][SerializeField] private TextMeshProUGUI[] _slotName;
    [Header("취소 버튼")][SerializeField] private Button _cancelButton;

    [SerializeField] private SlotMachine _slotMachine;
    private List<EnhanceBase> _tempList = new();

    private void Awake() => gameObject.SetActive(false);
    private void OnEnable() => SetSlot();
    private void OnDisable()
    {
        UnbindEvents();
        Notify();
    }

    private void SetSlot()
    {
        ServiceLocator.Get<IGameService>().Pause();
        _tempList.Clear();
        _tempList = _slotMachine.RollDevil(_slotButtons.Length);
        for(int i = 0; i < _slotButtons.Length; i++)
        {
            int temp = i;
            _slotSprites[i].sprite = _tempList[i].EnhanceImage;
            _slotName[i].text = _tempList[i].Name;
            _slotButtons[i].onClick.AddListener(
                () =>
                {
                    EnhanceManager.Instance.ApplyEnhance(_tempList[temp]);
                    ServiceLocator.Get<IGameService>().Resume();
                    PlayerData data = ServiceLocator.Get<PlayerData>();
                    data.MaxHealth.Value = (int)(ServiceLocator.Get<PlayerData>().MaxHealth.Value * _healthRange);
                    if(data.CurrentHealth.Value > data.MaxHealth.Value) data.CurrentHealth.Value = data.MaxHealth.Value;
                    gameObject.SetActive(false);
                }
                );
        }
        _cancelButton.onClick.AddListener(() =>
        {
            ServiceLocator.Get<IGameService>().Resume();
            gameObject.SetActive(false);
        });
    }

    private void UnbindEvents()
    {
        foreach(Button button in _slotButtons)
        {
            button.onClick.RemoveAllListeners();
        }
    }

    private void Notify()
    {
        StageManager.Instance.OnDevilExited?.Invoke();
    }
}
