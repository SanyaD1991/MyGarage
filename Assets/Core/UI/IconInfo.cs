using Core.Model.Definitions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI
{
    public class IconInfo : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _label;

        public void SetData(PropertyCar property)
        {
            _icon.sprite = property.GetIcon;
            _label.text = property.GetValue.ToString();
        }
    }
}
