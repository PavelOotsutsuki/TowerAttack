using UnityEngine;
using Tools;
using Tools.Utils.FillComponents;
using Tools.Utils.Movements;
using System.Collections.Generic;
using Zenject;
using Servers;
using System;
using Cysharp.Threading.Tasks;

namespace GameFields.Persons.Tables
{
    internal class TableSeat : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private RectTransform _rectTransform;
        [Inject] private FightProcessDBManager _fightProcessDBManager;

        private bool? _isPlayerObject;
        //private string _name;

        private PersonEffect _personEffect;

        internal bool IsEmpty => _personEffect == null;
        internal PersonEffect PersonEffect => _personEffect;

        //internal void SetCard(Card card)
        //{
        //    _card = card;
        //    _card.ReadOnlyRectTransform.SetParent(_rectTransform);

        //    Movement cardMovement = _card.CardMovement;

        //    cardMovement.MoveLocalInstantly(Vector2.zero, Quaternion.identity.eulerAngles);
        //}
        internal void Init(bool? isPlayersObject)
        {
            _isPlayerObject = isPlayersObject;

            //switch (isPlayersObject)
            //{
            //    case true:
            //        _isPlayerObject = true;
            //        _name = nameof(TablePlayer);
            //        break;
            //    case false:
            //        _isPlayerObject = false;
            //        _name = nameof(TableAI);
            //        break;
            //    default:
            //        _isPlayerObject = null;
            //        _name = nameof(Table);
            //        break;
            //}
        }

        internal void SetCard(PersonEffect personEffect)
        {
            _personEffect = personEffect;
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayerObject, _personEffect.Card.LogID, "SET PERSONEFFECT", "TABLESEAT");
            _personEffect.Card.RORTransform.SetParent(_rectTransform);

            Movement cardMovement = _personEffect.Card.CardMovement;

            cardMovement.MoveLocalInstantly(Vector2.zero, Quaternion.identity.eulerAngles);
        }

        internal void Reset()
        {
            // WeakReference weakRef_personEffect = new WeakReference(_personEffect);

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayerObject, _personEffect.Card.LogID, "RESET PERSONEFFECT", "TABLESEAT");
            _personEffect.Dispose();
            _personEffect = null;
            // GC.Collect();

            // UniTask.Delay(5000).ContinueWith(() =>
            // {
            //     GC.Collect();

            //     if (weakRef_personEffect.IsAlive)
            //         Debug.LogError("PersonEffect всё ещё жив! Кто-то держит ссылку.");
            //     else
            //         Debug.Log("PersonEffect успешно собран GC.");
            // }).Forget();
        }

        private void OnDestroy()
        {
            _personEffect?.Dispose();
            _personEffect = null;

            _fightProcessDBManager = null;
            _rectTransform = null;
        }

        //internal bool IsCardEqual(Card card) => card == _card;

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(TableSeat))]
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