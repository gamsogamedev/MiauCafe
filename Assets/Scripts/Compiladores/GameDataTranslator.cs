using System;
using System.Collections.Generic;
using Compiladores;
using UnityEngine;
using Scriptables.Item;
using Item.General;

public class GameDataTranslator
{
    private Dictionary<string, IngredientScriptableObject> _ingredientLookup;
    private Dictionary<string, PedidoScriptableObject> _pedidoLookup;


    public DaySpawnerScriptableObject TranslateFullGameData(CompiladorDataOutput jsonData, string spawnerName)
    {
        _ingredientLookup = new Dictionary<string, IngredientScriptableObject>();
        _pedidoLookup = new Dictionary<string, PedidoScriptableObject>();


        PopulateIngredientsLookUp(jsonData);
        
        PopulatePedidosLookup(jsonData);

        return GenerateDaySpawner(jsonData, spawnerName);
    }

    private void PopulateIngredientsLookUp(CompiladorDataOutput jsonData)
    {
        foreach (var ingrediente in jsonData.ingredientes)
        {
            if (Enum.TryParse(ingrediente.tipo, out IngredientType parsedType))
            {
                IngredientScriptableObject realIngredient = ItemRegistry.GetIngredient(parsedType, ingrediente.tier);
                if (realIngredient != null)
                {
                    _ingredientLookup.Add(ingrediente.id, realIngredient);
                }
                else
                {
                    Debug.LogError($"[Translator] Falha ao buscar Ingrediente: {ingrediente.tipo} Tier {ingrediente.tier}");
                }
            }
        }
    }
    
    private void PopulatePedidosLookup(CompiladorDataOutput jsonData)
    {
        foreach (var pedido in jsonData.pedidos)
        {
            PedidoScriptableObject newPedido = ScriptableObject.CreateInstance<PedidoScriptableObject>();
            newPedido.name = pedido.id;
            newPedido.value = pedido.valor;
            newPedido.timer = pedido.tempo;
            newPedido.pedidos = new List<PedidoBase>(); 

            foreach (var item in pedido.itens)
            {
                if (_ingredientLookup.TryGetValue(item.ingredienteId, out IngredientScriptableObject ingredientSO))
                {
                    PedidoBase pBase = new PedidoBase 
                    { 
                        ingredient = ingredientSO, 
                        quantity = item.quantidade 
                    };
                    newPedido.pedidos.Add(pBase);
                }
                else
                {
                    Debug.LogError($"[Translator] Ingrediente '{item.ingredienteId}' referenciado no pedido '{pedido.id}' não foi encontrado!");
                }
            }

            _pedidoLookup.Add(pedido.id, newPedido);
        }
    }
    
    private DaySpawnerScriptableObject GenerateDaySpawner(CompiladorDataOutput jsonData, string spawnerName)
    {
        SpawnerDTO spawnerDto = jsonData.spawners.Find(s => s.id == spawnerName) ?? jsonData.spawners[0];

        DaySpawnerScriptableObject finalSpawner = ScriptableObject.CreateInstance<DaySpawnerScriptableObject>();
        finalSpawner.name = spawnerDto.id;
        finalSpawner.days = new List<Day>();

        foreach (var dia in spawnerDto.dias)
        {
            finalSpawner.days.Add(NovoDia(dia));
        }

        return finalSpawner;
    }
    
    private Day NovoDia(DiaDTO dia)
    {
        Day novoDia = new Day { clientList = new List<CompleteClient>() };

        foreach (string pedidoId in dia.clientesPedidosIds)
        {
            if (_pedidoLookup.TryGetValue(pedidoId, out PedidoScriptableObject pedidoRef))
            {
                CompleteClient novoCliente = new CompleteClient
                {
                    baseCat = CatRegistry.GetRandomCat(),
                    pedidos = pedidoRef
                };
                    
                novoDia.clientList.Add(novoCliente);
            }
            else
            {
                Debug.LogError($"[Translator] Pedido '{pedidoId}' referenciado no Dia não existe na memória!");
            }
        }

        return novoDia;
    }
}