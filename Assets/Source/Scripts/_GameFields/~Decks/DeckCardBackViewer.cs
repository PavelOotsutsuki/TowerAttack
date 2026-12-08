using System.Collections.Generic;
using Tools.Utils.FillComponents;
using UnityEngine;
using Tools;

namespace GameFields.Decks
{
    internal class DeckCardBackViewer : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private Transform _transform;
        [SerializeField] private DeckCardBack _template;
        [SerializeField] private float _offsetX = -10f;
        [SerializeField] private float _offsetY = 0f;

        private Stack<DeckCardBack> _cardBacks; // readonly

        private float _startPositionX;
        private float _startPositionY;

        public void Init(float startPositionX, float startPositionY)
        {
            StartInit();

            _cardBacks = new Stack<DeckCardBack>();

            _startPositionX = startPositionX;
            _startPositionY = startPositionY;
        }

        protected override void OnBeforeDestroy()
        {
            _transform = null;
            _template = null;
            _cardBacks = null;

            base.OnBeforeDestroy();
        }

        public int Count { get { CheckThis(); return _cardBacks.Count; } }

        public void Add()
        {
            CheckThis();

            int factor = _cardBacks.Count;

            DeckCardBack deckCardBack = Instantiate(_template, _transform);
            deckCardBack.Init();

            Vector2 cardBackPosition = new Vector2(_startPositionX + factor * _offsetX, _startPositionY + factor * _offsetY);

            deckCardBack.MoveOn(cardBackPosition);

            _cardBacks.Push(deckCardBack);
        }

        public void Remove()
        {
            CheckThis();

            if (_cardBacks.Count > 0)
            {
                DeckCardBack deckCardBack = _cardBacks.Pop();
                Destroy(deckCardBack.gameObject);
            }
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(DeckCardBackViewer))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineTransform()
            };

            return list;
        }

        [ContextMenu(nameof(DefineTransform))]
        private ComponentAttachInfo DefineTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _transform, ComponentLocationTypes.InThis);
        }
        #endregion 
    }
}