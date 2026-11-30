using System.Collections.Generic;
using UnityEngine;

public class MonsterService : IMonsterService
{
    private readonly Dictionary<GameObject, MonsterBase> _monsters = new();
    private readonly List<MonsterBase> _currentMonster = new();

    public void Add(GameObject monster)
    {
        if (!_monsters.ContainsKey(monster)) return;
        _monsters[monster] = monster.GetComponent<MonsterBase>();
    }

    public MonsterBase Get(GameObject monster)
    {
        if (!_monsters.ContainsKey(monster)) return null;
        return _monsters[monster];
    }

    public List<MonsterBase> GetList()
    {
        _currentMonster.Clear();

        foreach(KeyValuePair<GameObject, MonsterBase> montser in _monsters)
        {
            _currentMonster.Add(montser.Value);
        }

        return _currentMonster;
    }

    public void Remove(GameObject monster)
    {
        if (!_monsters.ContainsKey(monster)) return;
        _monsters.Remove(monster);
    }
}
