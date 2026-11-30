using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RouletteController : MonoBehaviour
{
    [SerializeField] private GameObject _cursor;
    [SerializeField] private List<Image> _items;
    [SerializeField] private Button _startButton;

    [SerializeField] private float _minTorque;
    [SerializeField] private float _maxTorque;

    [SerializeField] private Rigidbody2D _rigidBody;

    private void OnEnable() => Bind();
    private void OnDisable() => UnBind();

    private void RunRoulette()
    {
        float torque = Random.Range(_minTorque, _maxTorque);
        _rigidBody.AddTorque(torque);
    }

    private void Bind()
    {
        _startButton.onClick.AddListener(RunRoulette);
    }

    private void UnBind()
    {
        _startButton.onClick.RemoveListener(RunRoulette);
    }
}
