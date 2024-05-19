using System;
using UnityEngine;
namespace Core.Model.Definitions
{
    [Serializable]
    public struct PropertyCar        
    {
        [InventoryId] [SerializeField] private string _id;       
        [SerializeField] private int _value;
        public int GetValue => _value;
        public Sprite GetIcon => DefsFacade.I.PropertyCars.GetIcon(_id);
    }  
}