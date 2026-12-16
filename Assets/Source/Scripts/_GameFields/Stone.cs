using System.Collections.Generic;
using DG.Tweening;
using Tools.Utils.FillComponents;
using UnityEngine;
using Tools;

namespace GameFields
{
    public class Stone : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        private const float BoomDuration = 0.8f;
        private const float Offset = 3f;
        private const Ease BoomEase = Ease.InQuint;

        [SerializeField] private RectTransform _rectTransform;

        public void Init()
        {
            StartInit();
        }

        protected override void OnBeforeDestroy()
        {
            _rectTransform = null;

            base.OnBeforeDestroy();
        }

        public void Boom(float heightTower)
        {
            CheckThis();

            float xOffset = Random.Range(Offset * (-1), Offset);

            float positionX = _rectTransform.localPosition.x + xOffset;
            float positionY = (heightTower / 2) * (-1) + _rectTransform.rect.height / 2;
            float positionZ = _rectTransform.localPosition.z;

            _rectTransform.DOLocalMove(new Vector3(positionX, positionY, positionZ), BoomDuration).SetEase(BoomEase);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(Stone))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineRectTransform()
            };

            return list;
        }

        [ContextMenu(nameof(DefineRectTransform))]
        private ComponentAttachInfo DefineRectTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _rectTransform, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}