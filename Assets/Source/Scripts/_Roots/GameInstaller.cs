using System.Threading;
using Cards.Views.BigCardViews.Capabilities;
using GameFields.Signals;
using Servers;
using Servers.Loaders;
using Sounds;
using Tools.Loads;
using Tools.Utils.Screens;
using UnityEngine;
using Zenject;

namespace Roots
{
    public class GameInstaller : MonoInstaller
    {
        [Header("Sounds:")]

        [SerializeField] private ForegroundSoundConfig _foregroundSoundConfig;
        [SerializeField] private BackgroundSoundConfig _backgroundSoundConfig;

        [Header("Loads:")]

        [SerializeField] private LoadRoot _loadRoot;

        private CancellationTokenSource _gameRootCTS;

        private DBRoot _dBRoot;
        private ScreenRoot _screenRoot;
        private CardCapabilityDescription _cardCapabilityDescription;
        private GameRootCTSHolder _gameRootCTSHolder;
        private AudioLoader _audioLoader;
        private ImageLoader _imageLoader;

        public override void InstallBindings()
        {
            _gameRootCTS = new CancellationTokenSource();

            DeclareSignals();

            Container.Bind<BackgroundSoundConfig>().FromScriptableObject(_backgroundSoundConfig).AsSingle();
            Container.Bind<ForegroundSoundConfig>().FromScriptableObject(_foregroundSoundConfig).AsSingle();

            Container.Bind<LoadRoot>().FromInstance(_loadRoot).AsSingle();

            _audioLoader = new AudioLoader();
            Container.BindInterfacesAndSelfTo<AudioLoader>().FromInstance(_audioLoader).AsSingle();

            _imageLoader = new ImageLoader();
            Container.BindInterfacesAndSelfTo<ImageLoader>().FromInstance(_imageLoader).AsSingle();

            _dBRoot = new DBRoot(_loadRoot);
            Container.BindInterfacesAndSelfTo<DBRoot>().FromInstance(_dBRoot).AsSingle();

            _screenRoot = new ScreenRoot(_gameRootCTS.Token);
            Container.BindInterfacesAndSelfTo<ScreenRoot>().FromInstance(_screenRoot).AsSingle();

            _cardCapabilityDescription = new CardCapabilityDescription();
            Container.BindInterfacesAndSelfTo<CardCapabilityDescription>().FromInstance(_cardCapabilityDescription).AsSingle();

            _gameRootCTSHolder = new GameRootCTSHolder(_gameRootCTS);
            Container.BindInterfacesAndSelfTo<GameRootCTSHolder>().FromInstance(_gameRootCTSHolder).AsSingle();
        }

        private void DeclareSignals()
        {
            SignalBusInstaller.Install(Container);

            Container.DeclareSignal<DiscardCardsSignal>();
            Container.DeclareSignal<PushStepSignalPlayer>();
            Container.DeclareSignal<PushStepSignalEnemyAI>();
            Container.DeclareSignal<PersonWinSignal>();
        }
    }
}