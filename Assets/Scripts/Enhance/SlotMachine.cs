using System.Collections.Generic;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{
    [Header("레벨업 보상 갯수")]
    [SerializeField] private int _size;

    [Header("천사방 등급")]
    [SerializeField] private List<EnhanceGrade> _angelTable;

    [Header("악마방 등급")]
    [SerializeField] private List<EnhanceGrade> _devilTable;
    public List<Slot> GeneralSlotMachine = new();
    public Slot AngelSlotMachine = new();
    public Slot DevilSlotMachine = new();

    private HashSet<EnhanceGrade> _angelHashSet = new();
    private HashSet<EnhanceGrade> _devilHashSet = new();

    private void Awake() => Init();

    public bool TryGeneralSlot()
    {
        EnhanceBase temp;
        foreach(Slot slot in GeneralSlotMachine)
        {
            temp = EnhanceManager.Instance.GetRandom();
            if(temp == null) return false;
            
            slot.SetSlot(temp);
        }

        return true;
    }

    public bool TryAngelSlot()
    {
        EnhanceBase temp;

        temp = EnhanceManager.Instance.GetRandom(_angelHashSet);
        
        if (temp == null) return false;
        
        AngelSlotMachine.SetSlot(temp);
        return true;
    }

    public bool TryDevilSlot()
    {
        EnhanceBase temp;

        temp = EnhanceManager.Instance.GetRandom(_devilHashSet);

        if (temp == null) return false;

        DevilSlotMachine.SetSlot(temp);
        return true;
    }

    private void Init()
    {
        for(int i = 0; i < _size; i++)
        {
            Slot slot = new();
            GeneralSlotMachine.Add(slot);
        }

        foreach(EnhanceGrade angel in _angelTable) _angelHashSet.Add(angel);
        foreach (EnhanceGrade devil in _devilTable) _devilHashSet.Add(devil);
    }
}
