using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RouletteController : MonoBehaviour
{
    [SerializeField] private GameObject _cursor;
    [SerializeField] private List<GameObject> _items;
    [SerializeField] private Button _startButton;

    [SerializeField] private float _minTorque;
    [SerializeField] private float _maxTorque;

    [SerializeField] private Rigidbody2D _rigidBody;

    private void OnEnable() => Bind();
    private void OnDisable() => UnBind();

    private void RunRoulette()
    {
        float torque = Random.Range(_minTorque, _maxTorque);
        _rigidBody.angularVelocity = torque;
        Change();
    }

    private void StopRoulette()
    {
        _rigidBody.angularVelocity = 0;
        float dist = float.MaxValue;
        GameObject min = null;

        foreach(GameObject item in _items)
        {
            if(dist > Vector3.SqrMagnitude(_cursor.transform.position - item.transform.position))
            {
                dist = Vector3.SqrMagnitude(_cursor.transform.position - item.transform.position);
                min = item;
            }
        }

        Debug.Log($"당첨 : {min.name}");
    }

    private void Bind()
    {
        _startButton.onClick.AddListener(RunRoulette);
    }

    private void Change()
    {
        _startButton.onClick.RemoveAllListeners();
        _startButton.onClick.AddListener(StopRoulette);
    }

    private void UnBind()
    {
        _startButton.onClick.RemoveAllListeners();
    }
}
