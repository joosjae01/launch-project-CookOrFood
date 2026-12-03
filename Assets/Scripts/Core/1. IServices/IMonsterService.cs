using System.Collections.Generic;
using UnityEngine;

public interface IMonsterService
{
    public void Add(GameObject monster);
    public void Remove(GameObject monster);
    public MonsterController Get(GameObject monster);
    public List<MonsterController> GetList();
}
