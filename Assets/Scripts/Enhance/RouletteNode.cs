using UnityEngine;
using UnityEngine.UI;

public class RouletteNode : MonoBehaviour
{
    [SerializeField] private Sprite _default;
    [SerializeField] private Image _icon;
    [SerializeField] private float _amount;

    private EnhanceBase _enhance;
    private void OnEnable()
    {
        _icon.sprite = _default;
    }

    public void SetEnhance()
    {
        _enhance = EnhanceManager.Instance.GetRandom();
        _icon.sprite = _enhance.EnhanceImage;
        gameObject.SetActive(true);
    }

    public void GetEffect()
    {
        if(_enhance != null)
        {
            EnhanceManager.Instance.ApplyEnhance(_enhance);
            Debug.Log($"{gameObject.name} : {_enhance.Name} 당첨");
        }
        else
        {
            GameManager.Instance.CurrentPlayerData.CurrentHealth.Value += _amount;
            Debug.Log($"{gameObject.name} : 체력 회복 당첨");
        }
    }

    private void OnDisable()
    {
        _enhance = null;
    }
}
