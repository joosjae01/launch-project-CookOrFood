using System.Collections.Generic;
using UnityEngine;

public class GeneralSlotBinder : MonoBehaviour
{
    [SerializeField] private List<SlotView> _slotView;
    [SerializeField] private SlotMachine _slotMachine;
    private IGameService _gameService;

    private void Awake() => gameObject.SetActive(false);

    private void OnEnable()
    {
        GetServices();
        Init();
    }
    private void OnDisable()
    {
        ReturnToGame();
    }

    private void Init()
    {
        _slotMachine.TryGeneralSlot();
        _gameService.Pause();

        for (int i = 0; i < _slotView.Count; i++)
        {
            _slotView[i].enhance = _slotMachine.GeneralSlotMachine[i].Enhance;
            _slotView[i].RefreshName(_slotMachine.GeneralSlotMachine[i].Name);
            _slotView[i].RefreshDesc(_slotMachine.GeneralSlotMachine[i].Desc);
            _slotView[i].RefreshImage(_slotMachine.GeneralSlotMachine[i].Icon);
            _slotView[i].RefreshButton(gameObject);
        }
    }

    private void ReturnToGame()
    {
        if (_gameService == null) return;
        _gameService.Resume();
    }

    private void GetServices()
    {
        if (_gameService != null) return;
        _gameService = ServiceLocator.Get<IGameService>();
    }
}
