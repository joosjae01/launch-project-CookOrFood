using System.Collections.Generic;
public class DamageContext
{
    private float _attackValue;
    private float _critRate;
    private float _critScale;
    private List<float> _additions = new();
    private List<float> _multifliers = new();
    private List<float> _extras = new();

    public DamageContext(WeaponData data) => Reset(data);

    public void Reset(WeaponData data)
    {
        _attackValue = data.AttackValue;
        _critScale = data.CritDamage;
        _additions.Clear();
        _multifliers.Clear();
        _extras.Clear();
    }

    public void AddAddition(float value) => _additions.Add(value);
    public void AddMultiflier(float value) => _multifliers.Add(value);
    public void AddExtra(float value) => _extras.Add(value);

    public float Calculate()
    {
        float tempCritRate = UnityEngine.Random.Range(0.0f, 100.0f);
        if (tempCritRate <= _critRate) AddMultiflier(_critScale);

        float addition = 1;
        foreach(float add in _additions) addition += add;

        float multiflier = 1;
        foreach(float mult in _multifliers) multiflier *= mult;

        float extra = 0;
        foreach(float ex in _extras) extra += ex;

        float result = (_attackValue * addition * multiflier) + extra;

        return result;
    }
}
