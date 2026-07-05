using System;
using System.Collections.Generic;

[Serializable]
public class CompiladorDataOutput
{
    public List<IngredienteDTO> ingredientes;
    public List<PedidoDTO> pedidos;
    public List<SpawnerDTO> spawners;
}

[Serializable]
public class IngredienteDTO
{
    public string id;
    public string tipo;
    public int tier;
}

[Serializable]
public class PedidoDTO
{
    public string id;
    public int valor;
    public float tempo;
    public List<ItemPedidoDTO> itens;
}

[Serializable]
public class ItemPedidoDTO
{
    public string ingredienteId;
    public int quantidade;
}

[Serializable]
public class SpawnerDTO
{
    public string id;
    public List<DiaDTO> dias;
}

[Serializable]
public class DiaDTO
{
    public List<string> clientesPedidosIds;
}