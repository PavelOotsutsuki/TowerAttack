using System;
using System.Threading;
using Cards.Effects;
using Cards.Sounds;
using GameFields.CardTransits;
using GameFields.Histories;
using GameFields.InformationLabels;
using GameFields.Persons;
using GameFields.Persons.EffectHandlers;
using GameFields.Persons.EffectHandlers.Brothers;
using Servers;
using UnityEngine;
using Tools;
using Zenject;

namespace GameFields.Effects
{
    public class EffectFactory : IEffectFactory, IDisposable
    {
        private IPersonsState _personsState; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private InformationLabel _informationLabel; // readonly
        private CardEffectConfig _voidEffectConfig; // readonly
        private CardTransitManager _cardTransitManager; // readonly
        private VariantCardCreator _variantCardCreator; // readonly
        private BrothersEffectHandlerRoot _brothersEffectHandlerRoot; // readonly
        private SignalBus _bus; // readonly
        private PersonEffectsHandlerRoot _personEffectsHandlerRoot; // readonly
        private DiscardManager _discardManager; // readonly
        private LoseActionsRoot _loseActionsRoot; // readonly
        private CardSoundRoot _cardSoundRoot; // readonly
        private AwakeSoundReproducer _awakeSoundReproducer; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly
        private HistoryRoot _historyRoot; // readonly
        private readonly CancellationToken _fightToken;
        private FightProcessDBManager _fightProcessDBManager; // readonly

        private bool _isDisposed = false;

        public EffectFactory(IPersonsState personsState, CardLocationViewRoot viewRoot, InformationLabel informationLabel,
            CardTransitManager cardTransitManager, VariantCardCreator variantCardCreator, BrothersEffectHandlerRoot brothersEffectHandler,
            SignalBus bus, PersonEffectsHandlerRoot personEffectsHandlerRoot, DiscardManager discardManager, LoseActionsRoot loseActionsRoot,
            CardSoundRoot cardSoundRoot, ViewTransitTypesRoot typesRoot, HistoryRoot historyRoot, CancellationToken fightToken,
            FightProcessDBManager fightProcessDBManager)
        {
            _personsState = personsState;
            _viewRoot = viewRoot;
            _informationLabel = informationLabel;
            _cardTransitManager = cardTransitManager;
            _variantCardCreator = variantCardCreator;
            _brothersEffectHandlerRoot = brothersEffectHandler;
            _bus = bus;
            _personEffectsHandlerRoot = personEffectsHandlerRoot;
            _discardManager = discardManager;
            _loseActionsRoot = loseActionsRoot;
            _cardSoundRoot = cardSoundRoot;
            _typesRoot = typesRoot;
            _historyRoot = historyRoot;
            _fightToken = fightToken;
            _fightProcessDBManager = fightProcessDBManager;

            _awakeSoundReproducer = new AwakeSoundReproducer(_cardSoundRoot, _viewRoot, typesRoot, _personsState);

            _voidEffectConfig = ScriptableObject.CreateInstance<CardEffectConfig>();
        }
        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;
            Debug.Log($"Dispose: {GetType().Name}()");

            _awakeSoundReproducer.Dispose();

            _personsState = null;
            _viewRoot = null;
            _informationLabel = null;
            _voidEffectConfig = null;
            _cardTransitManager = null;
            _variantCardCreator = null;
            _brothersEffectHandlerRoot = null;
            _bus = null;
            _personEffectsHandlerRoot = null;
            _discardManager = null;
            _loseActionsRoot = null;
            _cardSoundRoot = null;
            _awakeSoundReproducer = null;
            _typesRoot = null;
            _historyRoot = null;
            _fightProcessDBManager = null;
        }

        public void Create(CardEffectConfigPair cardEffectConfigPair)
        {
            if (_isDisposed)
                throw new Exception($"Объект {GetType().Name} is Disposed!");

            CardSoundLogic currentCardSoundLogic = cardEffectConfigPair.CardEffectData.CardSoundLogic;

            _awakeSoundReproducer.Play(currentCardSoundLogic);

            bool isRememberEffect = true;
            ICardEffectConfig currentEffectConfig = cardEffectConfigPair.CardEffectConfig;
            Effect effect;

            if (currentEffectConfig.Type == EffectType.TimeLord)
            {
                currentEffectConfig = _personsState.Deactive.LastEffect.Type == EffectType.TimeLord ? _voidEffectConfig : _personsState.Deactive.LastEffect;
            }

            if (_personsState.Active.IsWiseEffectActive)
            {
                isRememberEffect = false;
                currentEffectConfig = _voidEffectConfig;
            }
            else if (_personsState.Active.TryUseScarecrowEffect)
            {
                isRememberEffect = false;
                currentEffectConfig = _voidEffectConfig;
            }

            CardEffectConfigPair cardEffectConfigPairForCreateEffect = new CardEffectConfigPair(cardEffectConfigPair.Card, currentEffectConfig, cardEffectConfigPair.CardEffectData.CardSoundLogic);
            CardEffectConfigPair cardEffectConfigPairForSaveInPerson = new CardEffectConfigPair(cardEffectConfigPair.Card, cardEffectConfigPair.CardEffectConfig, cardEffectConfigPair.CardEffectData.CardSoundLogic);

            EffectDuration effectDuration = new EffectDuration();

            if (_personsState.Active.IsDoubleEffect)
            {
                effect = new DoubleEffect(CreateEffect, cardEffectConfigPairForCreateEffect, _bus, effectDuration, _personEffectsHandlerRoot,
                    _historyRoot, _personsState.Active, _fightToken, _fightProcessDBManager);
            }
            else
            {
                effect = CreateEffect(cardEffectConfigPairForCreateEffect, effectDuration);
            }

            // Тут эффект создает реально используемый, а конфиг должен быть разыгранной карты

            PersonEffect personEffect = new PersonEffect(effect, effectDuration, cardEffectConfigPairForSaveInPerson, _fightProcessDBManager,
                _personsState.Active is IPlayerObject ? true : false);

            _personsState.Active.StartEffect(personEffect, isRememberEffect);
        }

        private Effect CreateEffect(CardEffectConfigPair cardEffectConfigPair, EffectDuration effectDuration)
        {
            return CreateEffect(cardEffectConfigPair.CardEffectConfig.Type, cardEffectConfigPair.CardEffectData, effectDuration);
        }

        private Effect CreateEffect(EffectType effectType, CardEffectData data, EffectDuration effectDuration)
        {
            EffectData effectData = new EffectData(_bus, data, effectDuration, _personEffectsHandlerRoot, _historyRoot, _personsState.Active,
                _fightToken, _fightProcessDBManager, effectType);

            Effect effect = effectType switch
            {
                EffectType.Void => new VoidEffect(effectData),
                EffectType.Zhyzha => new ZhyzhaEffect(_personsState.Deactive, effectData),
                EffectType.Greedy => new GreedyEffect(_viewRoot, _cardTransitManager, effectData),
                EffectType.Pyromancer => new PyromancerEffect(_personsState.Deactive, effectData),
                EffectType.CoolBookie => new CoolBookieEffect(effectData),
                EffectType.BlindOldMan => new BlindOldManEffect(effectData),
                EffectType.DetectiveRhodes => new DetectiveRhodesEffect(_personsState.Deactive, _cardTransitManager,
                _viewRoot, _informationLabel, _typesRoot, effectData),
                EffectType.BlueGnome => new BlueGnomeEffect(effectData),
                EffectType.TimeLord => new VoidEffect(effectData),// new TimeLordEffect(_personsState.Deactive, this),
                EffectType.ThreeGuys => new ThreeGuysEffect(effectData),
                EffectType.TimeMistress => new TimeMistressEffect(_viewRoot, _cardTransitManager,
                _typesRoot, effectData),
                EffectType.SharpSnake => new SharpSnakeEffect(_personsState.Deactive, _viewRoot,
                _typesRoot, effectData),
                EffectType.ImpArmy => new ImpArmyEffect(_personsState.Deactive, effectData),
                EffectType.CursedMark => new VoidEffect(effectData), // Нельзя разыграть, мб стоит выдать экспшн
                EffectType.RushingMailman => new RushingMailmanEffect(effectData),
                EffectType.Schemer => new SchemerEffect(_personsState.Deactive, effectData),
                EffectType.Mime => new MimeEffect(_personsState.Deactive, _viewRoot, _informationLabel,
                _typesRoot, effectData),
                EffectType.RedGnome => new RedGnomeEffect(effectData),
                EffectType.TimeChild => new TimeChildEffect(_viewRoot, _cardTransitManager, _typesRoot, effectData),
                EffectType.Undergrounder => new UndergrounderEffect(_viewRoot, effectData),
                EffectType.RobinGood => new RobinGoodEffect(_personsState.Deactive, _viewRoot, effectData),
                EffectType.General => new GeneralEffect(effectData),
                EffectType.FateMistress => new FateMistressEffect(_variantCardCreator, CreateEffect, effectType, effectData),
                EffectType.FateMistress_FatefulAttack => new FateMistress_FatefulAttackEffect(_loseActionsRoot, _viewRoot,
                _typesRoot, effectData),
                EffectType.FateMistress_FatesInevitability => new FateMistress_FatesInevitabilityEffect(effectData),
                EffectType.FoolishMonk => new FoolishMonkEffect(_viewRoot, _cardTransitManager, _typesRoot, effectData),
                EffectType.LeftEyedSister => new LeftEyedSisterEffect(_viewRoot, _cardTransitManager,
                _typesRoot, effectData),
                EffectType.JusticeBull => new JusticeBullEffect(_variantCardCreator, CreateEffect, effectType,
                effectData),
                EffectType.JusticeBull_SmallerOnesArmy => new JusticeBull_SmallerOnesArmyEffect(_personsState.Deactive, _informationLabel,
                CreateEffect, effectData),
                EffectType.JusticeBull_BigOnesArmy => new JusticeBull_BigOnesArmyEffect(_personsState.Deactive, _informationLabel,
                CreateEffect, effectData),
                EffectType.JusticeBull_TrueChoiceEffect => new JusticeBull_TrueChoiceEffect(effectData),
                EffectType.JusticeBull_FalseChoiceEffect => new JusticeBull_FalseChoiceEffect(effectData),
                EffectType.PatriarchCorall => new PatriarchCorallEffect(_personsState.Deactive, _cardTransitManager,
                _typesRoot, effectData),
                EffectType.GreenGnome => new GreenGnomeEffect(effectData),
                EffectType.LittleBrother => new LittleBrotherEffect(_brothersEffectHandlerRoot, effectData),
                EffectType.BrothersMother => new BrothersMotherEffect(effectData),
                EffectType.Scarecrow => new ScarecrowEffect(_personsState.Deactive, effectData),
                EffectType.LuckyHorseshoe => new VoidEffect(effectData), // Нельзя разыграть, мб стоит выдать экспшн
                EffectType.WiseMonk => new WiseMonkEffect(_personsState.Deactive, _viewRoot, _discardManager, _personEffectsHandlerRoot,
                _typesRoot, effectData),
                EffectType.CowsHerd => new CowsHerdEffect(_viewRoot, effectData),
                EffectType.HungryOgre => new HungryOgreEffect(_variantCardCreator, CreateEffect, effectType, effectData),
                EffectType.HungryOgre_SilentSearch => new HungryOgre_SilentSearchEffect(_personsState.Deactive, effectData),
                EffectType.HungryOgre_HighProfileCrime => new HungryOgre_HighProfileCrimeEffect(_personsState.Deactive, effectData),
                EffectType.Sharper => new SharperEffect(_viewRoot, _cardTransitManager, _typesRoot, effectData),
                EffectType.Gunner => new GunnerEffect(_personsState.Deactive, _viewRoot, _cardTransitManager,
                _cardSoundRoot, _typesRoot, effectData),
                EffectType.WhiteGnome => new WhiteGnomeEffect(effectData),
                EffectType.MiddleBrother => new MiddleBrotherEffect(_brothersEffectHandlerRoot, effectData),
                EffectType.DeadOgre => new DeadOgreEffect(_personsState.Deactive, effectData),
                EffectType.OutOfControlBus => new OutOfControlBusEffect(_personsState.Deactive, _viewRoot,
                _cardTransitManager, _typesRoot, effectData),
                EffectType.CursedMailman => new CursedMailmanEffect(_personsState.Deactive, effectData),
                EffectType.RightEyedSister => new RightEyedSisterEffect(_viewRoot, _cardTransitManager, effectData),
                EffectType.StrongOgre => new StrongOgreEffect(_variantCardCreator, CreateEffect, effectType, effectData),
                EffectType.StrongOgre_WeakBlow => new StrongOgre_WeakBlowEffect(_personsState.Deactive, effectData),
                EffectType.StrongOgre_StrongBlow => new StrongOgre_StrongBlowEffect(_personsState.Deactive, effectData),
                EffectType.MafiaBoss => new MafiaBossEffect(_personsState.Deactive, _viewRoot, _cardTransitManager,
                _typesRoot, effectData),
                EffectType.PyromancersManuscript => new VoidEffect(effectData),
                EffectType.FalsePrince => new FalsePrinceEffect(effectData),
                EffectType.BlackGnome => new BlackGnomeEffect(effectData),
                EffectType.BigBrother => new BigBrotherEffect(_brothersEffectHandlerRoot, effectData),
                EffectType.LastChance => new LastChanceEffect(_viewRoot, _cardTransitManager, _typesRoot, effectData),
                EffectType.FallenGuardian => new FallenGuardianEffect(_variantCardCreator, CreateEffect, effectType, effectData),
                EffectType.FallenGuardian_NightSight => new FallenGuardian_NightSightEffect(_personsState.Deactive, _informationLabel,
                CreateEffect, effectData),
                EffectType.FallenGuardian_HeightenedSenses => new FallenGuardian_HeightenedSensesEffect(_personsState.Deactive, _informationLabel,
                CreateEffect, effectData),
                EffectType.FallenGuardian_TrueChoiceEffect => new FallenGuardian_TrueChoiceEffect(effectData),
                EffectType.FallenGuardian_FalseChoiceEffect => new FallenGuardian_FalseChoiceEffect(_viewRoot,
                _cardTransitManager, _typesRoot, effectData),
                _ => throw new NullReferenceException("Effect is not founded")
            };

            return effect;
        }
    }
}