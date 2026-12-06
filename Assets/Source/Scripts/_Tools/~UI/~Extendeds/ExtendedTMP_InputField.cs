using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tools.UI.Extendeds
{
    public class ExtendedTMP_InputField : TMP_InputField
    {
        //private Action _onPointerClick;
        public event Action<ExtendedTMP_InputField> OnPointerClickEvent;

        protected override void OnDestroy()
        {
            OnPointerClickEvent = null;
            base.OnDestroy();

            Utils.Utils.CheckObjectOnExists(this, GetType().Name);
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (this == null)
                throw new Exception($"Объект {GetType().Name} уже уничтожен!");

            OnPointerClickEvent?.Invoke(this);

            base.OnPointerClick(eventData);
        }
    }
}