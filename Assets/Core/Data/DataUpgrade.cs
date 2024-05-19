using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Data
{
    public class DataUpgrade : MonoBehaviour
    {
        [SerializeField] private ItemTag[] LayerTag;
        [SerializeField] private List<DataU> _lisData = new();

        public int Count => _lisData.Count;      

        public bool FindTag(ItemTag tag)
        {
            for (int i = 0; i < LayerTag.Length; i++)
            {
                if (tag == LayerTag[i])
                {
                    return true;
                }
            }
            return false;
        }

        public void AddData(DataU data)
        {
            for (int i = 0; i < _lisData.Count; i++)
            {
                if (_lisData[i].Tag == data.Tag && i > 0)
                {
                    _lisData[i] = data;                   
                    return;
                }                
            }          
            _lisData.Add(data);
        }

        public DataU FindData(ItemTag tag)
        {
            for (int i = 0; i < _lisData.Count; i++)
            {
                if (_lisData[i].Tag == tag)
                {
                    return _lisData[i];
                }
            }
            return new();
        }

        public bool There(ItemTag tag)
        {
            for (int i = 0; i < _lisData.Count; i++)
            {
                if (_lisData[i].Tag == tag)
                {
                    return true;
                }
            }
            return false;
        }
    }
    [Serializable]
    public struct DataU
    {
        [SerializeField] private int _id;
        [SerializeField] private float _value;
        [SerializeField] private ItemTag _tag;
        public int Id => _id;
        public float Value => _value;
        public ItemTag Tag => _tag;

        public void SetData(int id, float value, ItemTag tag)
        {
            _id = id;
            _value = value;
            _tag = tag;
        }
    }
}
