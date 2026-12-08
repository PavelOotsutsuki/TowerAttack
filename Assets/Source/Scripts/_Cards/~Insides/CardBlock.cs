using UnityEngine;
using UnityEngine.UI;
using System;
using Tools;

namespace Cards.Insides
{
    [Serializable]
    public class CardBlock : TowerAttackSerializableDisposableClass
    {
        [SerializeField] private Image _frameImage;
        [SerializeField] private Color _enableFrameColor;
        [SerializeField] private Color _disableFrameColor;
        [SerializeField] private CanvasGroup _canvasGroup;

        public bool IsBlock { get { CheckThisIsAlive(); return _canvasGroup.blocksRaycasts == false; } }

        protected override void OnDispose()
        {
            _frameImage = null;
            _canvasGroup = null;

            base.OnDispose();
        }

        public void Block()
        {
            CheckThisIsAlive();

            _frameImage.color = _disableFrameColor;

            _canvasGroup.blocksRaycasts = false;
        }

        public void Unblock()
        {
            CheckThisIsAlive();

            _frameImage.color = _enableFrameColor;

            _canvasGroup.blocksRaycasts = true;
        }
    }
}