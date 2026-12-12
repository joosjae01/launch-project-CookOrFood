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
        List<EnhanceBase> tempList = EnhanceManager.Instance.GetRandom(_size);
        Debug.Log("tempList" + tempList.Count);
        Debug.Log("GeneralSlotMachine" + GeneralSlotMachine.Count);

        for(int i = 0; i < _size; i++) GeneralSlotMachine[i].SetSlot(tempList[i]);
        return true;
    }

    public List<EnhanceBase> RollAngel(int count) => EnhanceManager.Instance.GetRandom(_angelHashSet, count);
    public List<EnhanceBase> RollDevil(int count) => EnhanceManager.Instance.GetRandom(_devilHashSet, count);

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
