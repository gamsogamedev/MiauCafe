using UnityEngine;
using System.IO;
using Managers;

public class GameDataLoader : MonoBehaviour
{
    public string jsonFileName = "custom.json";

    void Start()
    {
        LoadCustomGameData();
    }

    public void LoadCustomGameData()
    {
        string directoryPath;

        #if UNITY_EDITOR
                directoryPath = Application.dataPath;
        #else
                directoryPath = Path.GetDirectoryName(Application.dataPath);
        #endif

        string fullPath = Path.Combine(directoryPath, jsonFileName);

        if (File.Exists(fullPath))
        {
            try
            {
                string jsonContent = File.ReadAllText(fullPath);

                CompiladorDataOutput parsedData = JsonUtility.FromJson<CompiladorDataOutput>(jsonContent);
                
                Debug.Log($"Found {parsedData.ingredientes.Count} Ingredients and {parsedData.pedidos.Count} Orders.");

                GameDataTranslator translator = new GameDataTranslator();
                
                DaySpawnerScriptableObject faseGerada = translator.TranslateFullGameData(parsedData, "CustomLevel-Compiladores");
                
                GameManager.Instance.SetNewDaySpawner(faseGerada);
            }
            catch (System.Exception e)
            {
                Debug.LogError(e.Message);
            }
        }
        else
        {
            Debug.LogError($"JSON nao encontrado no caminho esperado: {fullPath}");
        }
    }
    
    
}