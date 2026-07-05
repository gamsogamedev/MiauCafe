using System.Collections.Generic;

namespace Compiladores
{
    public static class CatRegistry
    {
        private static List<BaseCatScriptableObject> _catLookup;
        
        public static void Initialize(List<BaseCatScriptableObject> cats)
        {
            _catLookup = cats;
        }

        public static BaseCatScriptableObject GetRandomCat()
        {
            return _catLookup[UnityEngine.Random.Range(0, _catLookup.Count)];
        }
    }
}