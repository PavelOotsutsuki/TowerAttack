using System;
using System.Collections.Generic;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Cards.Animations.Curses
{
    [Serializable]
    internal class CardCurseAnimation : TowerAttackSerializableDisposableClass, IWorkable
    {
        [SerializeField] private Graphic[] _changedGraphics;

        private Dictionary<Graphic, Color> _changedGraphicsWithColor; // readonly

        private CurseAnimator _curseAnimator;

        public bool? IsActive { get; private set; } = null;

        public void Init(CurseAnimator curseAnimator)
        {
            StartInit();

            _changedGraphicsWithColor = new Dictionary<Graphic, Color>();

            if (_changedGraphics.Length <= 0)
                throw new Exception("Ну и что ты собрался обновлять? Хоть один объект закинь");

            _curseAnimator = curseAnimator;

            foreach (Graphic graphic in _changedGraphics)
            {
                _changedGraphicsWithColor.Add(graphic, graphic.color);
            }
        }
        protected override void OnDispose()
        {
            _changedGraphics = null;
            _changedGraphicsWithColor = null;
            _curseAnimator = null;

            base.OnDispose();
        }

        public void Reset()
        {
            CheckThis();

            foreach ((Graphic graphic, Color color) in _changedGraphicsWithColor)
            {
                graphic.color = color;
            }
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _curseAnimator.AddCard(_changedGraphicsWithColor);
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _curseAnimator.RemoveCard(_changedGraphics);
        }
    }
}