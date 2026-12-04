using System.Collections.Generic;
using UnityEngine;

public class MonsterService : IMonsterService
{
    private readonly Dictionary<GameObject, MonsterController> _monsters = new();
    private readonly List<MonsterController> _currentMonster = new();

    public void Add(GameObject monster)
    {
        if (!_monsters.ContainsKey(monster)) return;
        _monsters[monster] = monster.GetComponent<MonsterController>();
    }

    public MonsterController Get(GameObject monster)
    {
        if (!_monsters.ContainsKey(monster)) return null;
        return _monsters[monster];
    }

    public List<MonsterController> GetList()
    {
        _currentMonster.Clear();

        foreach(KeyValuePair<GameObject, MonsterController> montser in _monsters)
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
