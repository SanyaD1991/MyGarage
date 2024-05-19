using Cysharp.Threading.Tasks;
using Core.Components;
using Core.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Core.Managers
{    
    public class SpawnManager : LocalAssetLoader
    {
        private string _nameScene;
        public async UniTask Init(string name, ItemTag tag)
        {           
            List<SpawnPoint> allPoints = FindSpawn(tag);
            var _handle = await LoadInternal(name);
            GameObject go = await _handle.Task;

            if (go != null) 
            {
                for (int i = 0; i < allPoints.Count; i++)
                {
                    allPoints[i].DestroyChild();
                    Instantiate(go, allPoints[i].transform);
                    allPoints[i].AddHandle(_handle);
                }
            }
        }

        public async UniTask InitScene(string name)
        {
            await LoadScene(name);
            _nameScene = name;
        }

        private List<SpawnPoint> FindSpawn(ItemTag tag)
        {
            List<SpawnPoint> allPoints = FindObjectsOfType<SpawnPoint>().ToList();           
            for (int i=0; i < allPoints.Count; i++)
            {
                if(allPoints[i].GetTag != tag)
                {
                   allPoints.RemoveAt(i);
                }               
            }
            return allPoints;
        }


        public void TestInit(string name)
        {
            InitScene(name);
        }
    }  
}
