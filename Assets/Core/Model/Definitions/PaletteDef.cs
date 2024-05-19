using Core.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Defs/PaletteDef", fileName = "PaletteDef")]
[Serializable]

public class PaletteDef : ScriptableObject
{
    [SerializeField] private Palette[] _palette;

    public Color GetColor(ColorTag tag)
    {
        for(int i =0; i< _palette.Length; i++)
        {
            if (tag == _palette[i]._tag)
            {
                return _palette[i].GetColor;
            }
        }
        return default;
    }

    [Serializable]
    public struct Palette
    {
        [SerializeField] public ColorTag _tag;
        [SerializeField] private Color _color;
        public Color GetColor => _color;
    }
}
