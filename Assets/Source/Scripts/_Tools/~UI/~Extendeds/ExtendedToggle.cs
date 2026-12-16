using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Tools.UI.Extendeds
{
    public class ExtendedToggle : Toggle
    {
        private Action<RectTransform> _onSelect;

        protected override void OnDestroy()
        {
            _onSelect = null;
            base.OnDestroy();

            Utils.Utils.CheckObjectOnExists(this, GetType().Name, null);
        }

        public void Init(Action<RectTransform> onSelect)
        {
            if (this == null)
                throw new Exception($"Объект {GetType().Name} уже уничтожен!");

            _onSelect = onSelect;
        }

        public override void OnSelect(BaseEventData eventData)
        {
            if (this == null)
                throw new Exception($"Объект {GetType().Name} уже уничтожен!");

            _onSelect?.Invoke(gameObject.transform as RectTransform);

            base.OnSelect(eventData);
        }
    }
}