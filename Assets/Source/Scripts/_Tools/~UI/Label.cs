using System.Collections.Generic;
using TMPro;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Tools.UI
{
    public class Label : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private TMP_Text _text;

        [SerializeField] private LabelData _data;

        //public int TextLength => _text.text.Length;

        public void Init()
        {
            StartInit();

            _text.text = _data.StartText;
        }

        protected override void OnBeforeDestroy()
        {
            _text = null;
            _data = null;

            base.OnBeforeDestroy();
        }

        public void SetText(string text)
        {
            CheckThis();

            _text.text = text;
        }

        public void SetColor(Color color)
        {
            CheckThis();

            _text.color = color;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(Label))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineText()
            };

            return list;
        }

        [ContextMenu(nameof(DefineText))]
        private ComponentAttachInfo DefineText()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _text, ComponentLocationTypes.InThisElseChildren);
        }
        #endregion
    }
}