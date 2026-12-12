using UnityEngine;
using UnityEngine.UI;

public class RouletteNode : MonoBehaviour
{
    [SerializeField] private Sprite _default;
    [SerializeField] private Image _icon;
    [SerializeField] private int _amount;

    private EnhanceBase _enhance;

    public void SetEnhance()
    {
        _enhance = EnhanceManager.Instance.GetRandom();
        _icon.sprite = _enhance.EnhanceImage;
        gameObject.SetActive(true);
    }

    public EnhanceBase GetEffect()
    {
        if(_enhance != null)
        {
            EnhanceManager.Instance.ApplyEnhance(_enhance);
            return _enhance;
        }
        else
        {
            ServiceLocator.Get<PlayerData>().CurrentHealth.Value += _amount;
            return null;
        }
    }

    public Sprite GetIcon()
    {
        return _default;
    }

    private void OnDisable()
    {
        _enhance = null;
        _icon.sprite = _default;
    }
}
