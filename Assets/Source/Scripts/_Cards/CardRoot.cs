using System;
using System.Collections.Generic;
using System.Threading;
using Cards.Animations.Curses;
using Cards.Effects;
using Cards.Insides;
using Cards.Sounds;
using Cards.Views;
using Cards.Views.BigCardViews.Capabilities;
using Cysharp.Threading.Tasks;
using Servers;
using Servers.DTO;
using Servers.Loaders;
using TMPro;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using Zenject;

namespace Cards
{
    public class CardRoot : TowerAttackMonoBehaviour, ICardWatcher, ICardCreator, IAutomaticFillComponents
    {
        [SerializeField] private CurseAnimator _curseAnimator;
        [SerializeField] private CardCreator _cardCreator;
        [SerializeField] private StartCardsType _startCardsType;

        [Inject] private FightProcessDBManager _fightProcessDBManager;
        [Inject] private DBRoot _dBRoot;
        [Inject] private AudioLoader _audioLoader;
        [Inject] private ImageLoader _imageLoader;

        private List<Card> _allCards; // readonly
        private CardViewService _cardViewService;

        private IEffectFactory _effectFactory;
        private ICardDragAndDropHandler _cardDragAndDropHandler;
        private CardCapabilityDescription _cardCapabilityDescription;
        private CardSoundRoot _cardSoundRoot;
        private IFontSetter _fontSetter;
        private CancellationToken _fightToken;

        private string _allcardsMsg = "";

        public IReadOnlyList<Card> Cards { get { CheckThis(); return _allCards; } }

        public async UniTask Init(IEffectFactory effectFactory, ICardDragAndDropHandler cardDragAndDropHandler,
            CardCapabilityDescription cardCapabilityDescription, CardSoundRoot cardSoundRoot, IFontSetter fontSetter,
            CancellationToken fightToken, CardViewService cardViewService)
        {
            StartInit();

            _allCards = new List<Card>();

            _fightToken = fightToken;

            _curseAnimator.Init(_fightToken);
            _cardCreator.Init();

            //_bigCardRoot = bigCardRoot;
            //_bigCardRoot.Init(cardCapabilityDescription, _cardDescription);

            _effectFactory = effectFactory;
            _cardDragAndDropHandler = cardDragAndDropHandler;
            _cardCapabilityDescription = cardCapabilityDescription;
            _cardSoundRoot = cardSoundRoot;
            _fontSetter = fontSetter;

            //_cardViewService = new CardViewService(_bigCardRoot);
            _cardViewService = cardViewService;

            if (_startCardsType != StartCardsType.DB)
            {
                using StartCards startCards = new StartCards(_startCardsType);

                foreach (EffectType cardName in startCards.StartCardNames)
                {
                    await CreateCard(cardName, transform, _fightToken);
                }

                Debug.Log(_allcardsMsg);
            }
            else
            {
                GetFightCardsDataDTO[] fightCardsData = await _dBRoot.GetFightCardsData(_fightToken);

                if (fightCardsData.Length <= 0)
                    throw new Exception("Не найдено карт в БД");

                foreach (GetFightCardsDataDTO cardData in fightCardsData)
                {
                    CreateCard(cardData, transform, _fightToken).Forget();
                }
            }
        }

        protected override void OnBeforeDestroy()
        {
            _curseAnimator.Dispose();

            _curseAnimator = null;
            _cardCreator = null;
            _fightProcessDBManager = null;
            _dBRoot = null;
            _audioLoader = null;
            _imageLoader = null;
            _allCards = null;
            _cardViewService = null;
            _effectFactory = null;
            _cardDragAndDropHandler = null;
            _cardCapabilityDescription = null;
            _cardSoundRoot = null;
            _fontSetter = null;

            base.OnBeforeDestroy();
        }

        public async UniTask<Card> CreateCard(GetFightCardsDataDTO cardData, Transform parent, CancellationToken token)
        {
            CheckThis();

            return null;
        }

        public Card CreateCard(EffectType cardName, Transform parent)
        {
            CheckThis();

            Card createdCard = _cardCreator.CreateInstantly(cardName, parent);
            createdCard.Init(_effectFactory, _cardViewService, _cardDragAndDropHandler, _curseAnimator,
                _cardCapabilityDescription, _cardSoundRoot, _fightToken, _dBRoot, null, null);

            _allcardsMsg += $"{createdCard.ViewData.Number}: {(int)createdCard.CardPersonType}\n";
            _fightProcessDBManager.WriteFightProcessAction(-1, null, createdCard.LogID, "CREATE", "CARD");

            TMP_Text[] cardTexts = createdCard.gameObject.GetComponentsInChildren<TMP_Text>(true);
            _fontSetter.SetFont(cardTexts);

            _allCards.Add(createdCard);

            return createdCard;
        }

        public async UniTask<Card> CreateCard(EffectType cardName, Transform parent, CancellationToken token)
        {
            CheckThis();

            Card createdCard = _cardCreator.CreateInstantly(cardName, parent);

            try
            {
                string baseUrl = _cardCreator.GetAudioUrl(cardName);

                AudioClip[] clips = await _audioLoader.GetClipsAsync(new StringIntPair { key = baseUrl, value = -1 }, token);
                Sprite icon = await _imageLoader.GetImageAsync(baseUrl, token);

                CardSoundConfigDB cardSoundConfigDB = new CardSoundConfigDB(clips);
                CardViewConfigDB cardViewConfigDB = new CardViewConfigDB(icon);

                createdCard.Init(_effectFactory, _cardViewService, _cardDragAndDropHandler, _curseAnimator,
                    _cardCapabilityDescription, _cardSoundRoot, _fightToken, _dBRoot, cardSoundConfigDB, cardViewConfigDB);

                _allcardsMsg += $"{createdCard.ViewData.Number}: {(int)createdCard.CardPersonType}\n";
                _fightProcessDBManager.WriteFightProcessAction(-1, null, createdCard.LogID, "CREATE", "CARD");

                TMP_Text[] cardTexts = createdCard.gameObject.GetComponentsInChildren<TMP_Text>(true);
                _fontSetter.SetFont(cardTexts);
            }
            catch (Exception ex)
            {
                Debug.Log($"Exception {nameof(CreateCard)}: {ex.Message}");
            }

            _allCards.Add(createdCard);

            return createdCard;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(CardRoot))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                //DefineBigCardRoot(),
                DefineCardCreator(),
                //DefineCardDescription()
            };

            return list;
        }

        //[ContextMenu(nameof(DefineBigCardRoot))]
        //private ComponentAttachInfo DefineBigCardRoot()
        //{
        //   return AutomaticFillComponents.DefineComponent(this, ref _bigCardRoot, ComponentLocationTypes.InChildren);
        //}

        [ContextMenu(nameof(DefineCardCreator))]
        private ComponentAttachInfo DefineCardCreator()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _cardCreator, ComponentLocationTypes.InThis);
        }

        //[ContextMenu(nameof(DefineCardDescription))]
        //private ComponentAttachInfo DefineCardDescription()
        //{
        //    return AutomaticFillComponents.DefineComponent(this, ref _cardDescription, ComponentLocationTypes.InScene);
        //}
        #endregion
    }
}