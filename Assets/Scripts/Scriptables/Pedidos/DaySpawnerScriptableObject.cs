using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Day
{
    public List<CompleteClient> clientList;
}

[Serializable]
public class CompleteClient
{
    public BaseCatScriptableObject baseCat;
    public PedidoScriptableObject pedidos;
}

[CreateAssetMenu(fileName = "DaySpawnerScriptableObject", menuName = "Pedido/DaySpawnerScriptableObject")]
public class DaySpawnerScriptableObject : ScriptableObject
{
    public List<Day> days;
}
