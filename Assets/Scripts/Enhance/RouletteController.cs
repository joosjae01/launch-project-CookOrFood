using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RouletteController : MonoBehaviour
{
    [SerializeField] private GameObject _cursor;
    [SerializeField] private List<RouletteNode> _items;
    [SerializeField] private Button _startButton;
    [SerializeField] private TextMeshProUGUI _buttonText;
    
    [SerializeField] private GameObject _rewardSlot;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Image _rewardImage;

    [SerializeField] private float _spinSpeed;
    private bool _onSpin;

    [SerializeField] private Transform _transform;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        Set();
        Bind();
        _onSpin = false;
        _rewardSlot.gameObject.SetActive(false);
    }

    private void Update()
    {
        if(_onSpin) _transform.Rotate(Vector3.forward * _spinSpeed * Time.unscaledDeltaTime);
    }

    private void OnDisable() => UnBind();

    private void Set()
    {
        ServiceLocator.Get<IGameService>().Pause();
        int count = Random.Range(3, 6);

        for (int i = _items.Count; i > 0; i--)
        {
            int index = Random.Range(0, i);

            (_items[i - 1], _items[index]) = (_items[index], _items[i - 1]);
        }

        for(int i = 0; i < count; i++)
        {
            _items[i].SetEnhance();
        }

        _buttonText.text = "회전!";
    }

    private void Spin()
    {
        _onSpin = true;
        Change(Stop);
        _buttonText.text = "정지!";
    }

    private void Stop()
    {
        _onSpin = false;
        float dist = float.MaxValue;
        RouletteNode min = null;

        foreach(RouletteNode item in _items)
        {
            if(dist > Vector3.SqrMagnitude(_cursor.transform.position - item.transform.position))
            {
                dist = Vector3.SqrMagnitude(_cursor.transform.position - item.transform.position);
                min = item;
            }
        }
        EnhanceBase reward = min.GetEffect();

        if(reward != null)
        {
            _rewardImage.sprite = reward.EnhanceImage;
            _rewardText.text = $"{reward.Name} 당첨!";
            _rewardSlot.SetActive(true);
        }
        else
        {
            _rewardImage.sprite = min.GetIcon();
            _rewardText.text = $"체력 회복 당첨!";
            _rewardSlot.SetActive(true);
        }
        

        Change(Quit);
        _buttonText.text = "나가기";
    }

    private void Quit()
    {
        StageManager.Instance.OnRouletteExited?.Invoke();
        ServiceLocator.Get<IGameService>().Resume();
        gameObject.SetActive(false);
        _rewardSlot.SetActive(false);
    }

    private void Bind()
    {
        _startButton.onClick.AddListener(Spin);
    }

    private void Change(UnityAction action)
    {
        _startButton.onClick.RemoveAllListeners();
        _startButton.onClick.AddListener(action);
    }

    private void UnBind()
    {
        _startButton.onClick.RemoveAllListeners();
    }
}
