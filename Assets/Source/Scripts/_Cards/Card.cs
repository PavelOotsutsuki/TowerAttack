using System;
using System.Collections.Generic;
using System.Threading;
using Cards.AiLogics;
using Cards.Animations;
using Cards.Animations.Curses;
using Cards.Animations.Fires;
using Cards.Effects;
using Cards.Insides;
using Cards.Sounds;
using Cards.Views;
using Cards.Views.BigCardViews.Capabilities;
using Cards.Views.BigCardViews.CardDescriptions;
using Servers;
using Tools;
using Tools.Settings;
using Tools.Utils;
using Tools.Utils.FillComponents;
using Tools.Utils.Movements;
using UnityEngine;
using Tools;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Cards
{
    public class Card : TowerAttackMonoBehaviour, ICardTransformable, IDiscoverable, ICardNumber, IFeatureRechanger, IAutomaticFillComponents
    {
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private CardPaper _cardPaper;

        [FormerlySerializedAs("_config")]
        [SerializeField] private CardConfig _configSO;

        [SerializeField] private Image _background;
        [SerializeField] private CardSoundLogic _cardSoundLogic;
        [SerializeField] private CardCharacter _cardCharacterTemplate;

        private readonly Vector3 _defaultScaleVector = new Vector3(1f, 1f, 1f);

        private CardCharacter _character;
        private CardEffectManager _cardEffectManager;
        private CardViewData _viewData;
        private CardSpriteModeManager _cardSpriteModeManager;
        private CancellationTokenSource _cardCTS;
        private Guid _cardGlobalGuid;
        private bool _isVisibleForPlayerExtra;

        //private CardDescription _cardDescription;
        private CardViewService _cardViewService;
        private ICardConfig _config;

        private ICardState _currentState;

        public ReadOnlyRectTransform RORTransform { get; private set; }
        public Movement CardMovement { get; private set; }
        public Vector3 DefaultScaleVector => _defaultScaleVector;
        public CardViewData ViewData => _viewData;
        public Image Background => _background;
        public SideType CurrentSide => _cardPaper.CurrentSide;
        public CardCapability CardCapability => _config.CardCapability;
        public CardPersonType CardPersonType => _config.CardPersonType; // ДЛЯ ТЕСТА. В ИГРЕ НЕ НУЖНО ПОКА
        public EffectType EffectType => _config.Effect.Type;
        public ICardEffectConfig EffectConfig => _config.Effect;
        public bool IsVisibleByPlayer
        {
            get
            {
                if (_isVisibleForPlayerExtra == true)
                {
                    _isVisibleForPlayerExtra = false;
                    return true;
                }

                return _cardPaper.CurrentSide == SideType.Front || _currentState is CardCharacter;
            }
        }
        //public string Name => _config.CardViewConfig.Name;

        public bool IsCursed => _cardSpriteModeManager.IsCursed;
        public bool IsLuckyHorseshoe => _config.Effect.Type == EffectType.LuckyHorseshoe;
        public bool IsFired => _cardPaper.IsFired;
        public bool IsPyromancersManuscript => _config.Effect.Type == EffectType.PyromancersManuscript;
        public CancellationToken CardToken => _cardCTS.Token;
        public Guid GUID => _cardGlobalGuid;
        public string LogID => $"{_cardGlobalGuid.ToString()} + ({_configSO.CardViewConfig.Number.ToString()})";
        public CardDataForAiLogic CardDataForAiLogic => new CardDataForAiLogic(CardCapability, EffectType, IsCursed);

        internal void Init(IEffectFactory effectFactory, CardViewService cardViewService,
            ICardDragAndDropHandler cardDragAndDropHandler, CurseAnimator curseAnimator,
            CardCapabilityDescription cardCapabilityDescription, CardSoundRoot cardSoundRoot,
            CardDescription cardDescription, CancellationToken fightToken, DBRoot dBRoot, CardSoundConfigDB cardSoundConfigDB,
            CardViewConfigDB cardViewConfigDB
            //CardConfigDB cardConfigDB
            )
        {
            _cardCTS = CancellationTokenSource.CreateLinkedTokenSource(fightToken);

            // if (cardConfigDB == null)
            // {
            //     _config = _configSO;
            // }
            // else
            // {
            //     _config = cardConfigDB;
            // }
            _configSO.SetSoundConfig(cardSoundConfigDB);
            _configSO.SetViewConfig(cardViewConfigDB);

            _config = _configSO;


            _cardGlobalGuid = _config.CardGlobalGuid;

            _isVisibleForPlayerExtra = false;
            RORTransform = new ReadOnlyRectTransform(_rectTransform);
            //_cardDescription = cardDescription;
            _cardViewService = cardViewService;
            _cardSoundLogic.Init(_config.SoundConfig.Sounds);
            _cardEffectManager = new CardEffectManager(_config.Effect, effectFactory, _cardSoundLogic);
            _viewData = new CardViewData(_config.CardViewConfig, _config.CardCapability);

            _cardSpriteModeManager = new CardSpriteModeManager(_config.Effect.Type);
            _rectTransform.localScale = _defaultScaleVector;
            CardMovement = new Movement(_rectTransform);

            _cardPaper.Init(this, cardViewService, ViewData, _rectTransform, cardDragAndDropHandler, _cardSpriteModeManager,
                curseAnimator, cardCapabilityDescription, cardSoundRoot, _cardSoundLogic, CardToken);

            CreateCardCharacter();
            SetState(_cardPaper);
        }

        //private Transform _parent;
        //private static int counter = 1;

        //public void Update()
        //{
        //    if (_parent == transform.parent)
        //        return;

        //    if (_fightProcessDBManager == null)
        //        return;

        //    if (_cardCTS == null)
        //        return;

        //    if (_cardCTS.IsCancellationRequested)
        //        return;

        //    //if (_parent == null)
        //    //{
        //    string oldParent = _parent?.ToString()?.Replace("(UnityEngine.RectTransform)", "")?.Trim() ?? "<ПУСТО>";
        //    if (oldParent != "<ПУСТО>")
        //    {
        //        oldParent = _parent.gameObject.name;
        //    }

        //    _parent = transform.parent;

        //    //string newParent = _parent?.ToString() ?? "<ПУСТО>";
        //    string newParent = _parent?.ToString()?.Replace("(UnityEngine.RectTransform)", "")?.Trim() ?? "<ПУСТО>";
        //    if (newParent != "<ПУСТО>")
        //    {
        //        newParent = _parent.gameObject.name;
        //    }


        //    _fightProcessDBManager.WriteFightProcessAction(1, true, _viewData.Number.ToString(), "OLD: " + oldParent, " NEW: " + newParent);
        //    //    return;
        //    //}
        //}

        public void SetVisibleForPlayerExtra()
        {
            _isVisibleForPlayerExtra = true;
        }

        public void SetCurseMode()
        {
            if (IsCursed)
                return;

            _cardSpriteModeManager.SetCurseMode();
            _viewData.ChangeFeature(_config.CardViewConfig.Feature + "\n<CAP_4>ПРОКЛЯТ</CAP_4>");
            _viewData.SetCurseMode();
            _cardPaper.SetView(_viewData);
        }

        public bool IsSuccessChoice(int number)
        {
            return _config.CardViewConfig.Number == number;
        }

        public void ResetDrag()
        {
            _cardPaper.ResetDrag();
        }

        public void EndDrag()
        {
            _cardPaper.EndDrag();
        }

        public void Kill()
        {
            Destroy(gameObject);
        }

        public void RechangeFeature(IEnumerable<TagValuePair> givenPairs = null)
        {
            _cardPaper.RechangeFeature(givenPairs);
        }

        public void Play()
        {
            CheckStateByNull();

            if (_currentState is not CardPaper)
            {
                throw new Exception("Try play not CardPaper. Card state: " + _currentState.ToString());
            }

            if (_character == null)
            {
                CreateCardCharacter();
            }

            SetState(_character);

            _cardEffectManager.Play(this);
        }

        public void SetDiscardSide()
        {
            CheckStateByNull();

            if (_currentState is not CardCharacter)
            {
                throw new Exception("Try discard not CardCharacter. Card state: " + _currentState.ToString());
            }

            SetState(_cardPaper);
        }

        public void SetSide(SideType sideType)
        {
            if (_currentState is not CardPaper)
            {
                SetState(_cardPaper);
            }

            _cardPaper.SetSide(sideType);
        }

        public void SetActiveInteraction(bool isActive)
        {
            _cardPaper.SetActiveInteraction(isActive);
        }

        public void Fire(float delay, CallbackHandler callbackHandler)
        {
            if (_currentState is not CardPaper)
            {
                throw new Exception("Try fire not CardPaper. Card state: " + _currentState.ToString());
            }

            OnFireLogicActivateData onFireLogicActivateData = new OnFireLogicActivateData(delay, callbackHandler, CardToken);
            _cardPaper.Fire(onFireLogicActivateData);
        }

        public void Rise()
        {
            if (_currentState is not CardPaper)
                throw new Exception("Try rise not CardPaper. Card state: " + _currentState.ToString());

            if (_cardPaper.IsFired == false)
                throw new Exception("Try rise no fired Card");

            gameObject.SetActive(true);
            _rectTransform.localScale = _defaultScaleVector;
            _cardPaper.RiseFromTheAshes(new CancellationTokenData(CardToken));

        }

        private void CreateCardCharacter()
        {
            // _character = Instantiate(_config.CardCharacter, _rectTransform);
            _character = Instantiate(_cardCharacterTemplate, _rectTransform);
            //_character.Init(_config.SoundConfig, _cardSoundVolume);
            //_character.Init(_config.CardViewConfig.Icon, _cardDescription, _cardPaper, CardToken);
            _character.Init(_config.CardViewConfig.Icon, _cardViewService, GameSettings.CardSize, RORTransform, _viewData, CardToken);
        }

        private void CheckStateByNull()
        {
            if (_currentState is null)
                throw new NullReferenceException("Current card state is null");
        }

        private void SetState(ICardState state)
        {
            _currentState?.Hide();
            _currentState = state;
            _currentState.Show();
        }

        private void OnDestroy()
        {
            Utils.DestroyCTS(ref _cardCTS);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(Card))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineRectTransform(),
                DefineCardPaper(),
                DefineCardSoundLogic()
            };

            return list;
        }

        [ContextMenu(nameof(DefineRectTransform))]
        private ComponentAttachInfo DefineRectTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _rectTransform, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineCardPaper))]
        private ComponentAttachInfo DefineCardPaper()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _cardPaper, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineCardSoundLogic))]
        private ComponentAttachInfo DefineCardSoundLogic()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _cardSoundLogic, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}