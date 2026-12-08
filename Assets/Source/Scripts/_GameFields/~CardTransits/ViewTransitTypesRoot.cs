using System;
using GameFields.Persons;
using Tools;

namespace GameFields.CardTransits
{
    public class ViewTransitTypesRoot : TowerAttackDisposableClass
    {
        private PersonTypesManager _personTypesManager; // readonly
        private DiscardPileTypes _discardPileTypes; // readonly
        private DeckTypes _deckTypes; // readonly
        private FireRootTypes _fireRootTypes; // readonly

        public ViewTransitTypesRoot()
        {
            _personTypesManager = new PersonTypesManager();
            _discardPileTypes = new DiscardPileTypes();
            _deckTypes = new DeckTypes();
            _fireRootTypes = new FireRootTypes();
        }

        protected override void OnDispose()
        {
            _personTypesManager = null;
            _discardPileTypes = null;
            _deckTypes = null;
            _fireRootTypes = null;

            base.OnDispose();
        }

        public PersonTypes GetPersonTypes(IPersonObject owner)
        {
            CheckThis();

            return _personTypesManager.GetPersonTypes(owner);
        }

        public DiscardPileTypes DiscardPile { get { CheckThis(); return _discardPileTypes; } }
        public DeckTypes Deck { get { CheckThis(); return _deckTypes; } }
        public FireRootTypes FireRoot { get { CheckThis(); return _fireRootTypes; } }

        public ViewType ConvertToViewType(TransitFromType transitFromType)
        {
            CheckThis();

            switch (transitFromType)
            {
                case TransitFromType.DiscardPile:
                    return ViewType.DiscardPile;
                case TransitFromType.FireRoot:
                    return ViewType.FireRoot;
                case TransitFromType.HandEnemy:
                    return ViewType.HandAI;
                case TransitFromType.HandPlayer:
                    return ViewType.HandPlayer;
                default:
                    throw new Exception($"Ошибка конвертации типов. Неизвестный тип {nameof(TransitFromType)}: {transitFromType}");
            }
        }

        public ViewType ConvertToViewType(TransitToType transitToType)
        {
            CheckThis();

            switch (transitToType)
            {
                case TransitToType.Deck:
                    return ViewType.Deck;
                case TransitToType.DiscardPile:
                    return ViewType.DiscardPile;
                case TransitToType.EnemyFirePool:
                    return ViewType.FireRoot;
                case TransitToType.PlayerFirePool:
                    return ViewType.FireRoot;
                case TransitToType.HandEnemy:
                    return ViewType.HandAI;
                case TransitToType.HandPlayer:
                    return ViewType.HandPlayer;
                default:
                    throw new Exception($"Ошибка конвертации типов. Неизвестный тип {nameof(TransitToType)}: {transitToType}");
            }
        }
    }
}