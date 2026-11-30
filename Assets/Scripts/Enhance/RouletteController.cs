using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RouletteController : MonoBehaviour
{
    [SerializeField] private GameObject _cursor;
    [SerializeField] private List<RouletteNode> _items;
    [SerializeField] private Button _startButton;

    [SerializeField] private float _minTorque;
    [SerializeField] private float _maxTorque;
    [SerializeField] private int _count;

    [SerializeField] private Rigidbody2D _rigidBody;

    private void OnEnable()
    {
        Set();
        Bind();
    }

    private void OnDisable() => UnBind();

    private void Set()
    {
        for (int i = _items.Count; i > 0; i--)
        {
            int index = Random.Range(0, i);

            (_items[i - 1], _items[index]) = (_items[index], _items[i - 1]);
        }

        for(int i = 0; i < _count; i++)
        {
            _items[i].SetEnhance();
        }
    }

    private void Spin()
    {
        float torque = Random.Range(_minTorque, _maxTorque);
        _rigidBody.angularVelocity = torque;
        Change();
    }

    private void Stop()
    {
        _rigidBody.angularVelocity = 0;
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

        min.GetEffect();
    }

    private void Bind()
    {
        _startButton.onClick.AddListener(Spin);
    }

    private void Change()
    {
        _startButton.onClick.RemoveAllListeners();
        _startButton.onClick.AddListener(Stop);
    }

    private void UnBind()
    {
        _startButton.onClick.RemoveAllListeners();
    }
}
