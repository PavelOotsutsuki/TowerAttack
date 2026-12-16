using System.Collections.Generic;
using Cards.Views;
using Tools;

namespace GameFields.LightControls
{
    public class CardDragAndDropLightController : TowerAttackDisposableClass, IWorkable<CardDragAndDropLightControllerActivateData>, IBlockable
    {
        private LightableObject _cardAttackZoneEnemyAI; // readonly
        private LightableObject _cardPlayingZonePlayer; // readonly
        private LightableObject _forgingLightableObject; // readonly
        private LightableObject _handTransferLightableObject; // readonly

        private LightController _lightController; // readonly

        private List<LightableObject> _currentObjects;

        public CardDragAndDropLightController(LightController lightController, LightableObject cardAttackZoneEnemyAI,
            LightableObject cardPlayingZonePlayer, LightableObject forgingLightableObject, LightableObject handTransferLightableObject)
        {
            _currentObjects = new List<LightableObject>();

            _lightController = lightController;

            _cardAttackZoneEnemyAI = cardAttackZoneEnemyAI;
            _cardPlayingZonePlayer = cardPlayingZonePlayer;
            _forgingLightableObject = forgingLightableObject;
            _handTransferLightableObject = handTransferLightableObject;
        }

        protected override void OnDispose()
        {
            _lightController.Dispose();

            _cardAttackZoneEnemyAI = null;
            _cardPlayingZonePlayer = null;
            _forgingLightableObject = null;
            _handTransferLightableObject = null;
            _lightController = null;
            _currentObjects = null;

            base.OnDispose();
        }

        public bool? IsActive { get; private set; } = null;

        public void Activate(CardDragAndDropLightControllerActivateData data)
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _currentObjects.Clear();

            if ((data.EffectFeature & CardCapability.Attack) == CardCapability.Attack)
                _currentObjects.Add(_cardAttackZoneEnemyAI);

            if ((data.EffectFeature & CardCapability.Play) == CardCapability.Play)
                _currentObjects.Add(_cardPlayingZonePlayer);

            if ((data.EffectFeature & CardCapability.GnomeForging) == CardCapability.GnomeForging)
                _currentObjects.Add(_forgingLightableObject);

            if ((data.EffectFeature & CardCapability.HandTransfer) == CardCapability.HandTransfer)
                _currentObjects.Add(_handTransferLightableObject);

            LightControllerActivateData lightControllerActivateData = new LightControllerActivateData(_currentObjects);
            _lightController.Activate(lightControllerActivateData);
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _lightController?.Deactivate();
        }

        public void Block()
        {
            CheckThis();

            _lightController.Block();
        }

        public void Unblock()
        {
            CheckThis();

            _lightController.Unblock();
        }
    }
}