using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cards;
using Cards.Views.BigCardViews;
using Cards.Views.BigCardViews.Capabilities;
using Cysharp.Threading.Tasks;
using Tools;
using Tools.Utils.FillComponents;
using Tools.Utils.Screens;
using UnityEngine;
using Tools;
using UnityEngine.EventSystems;
using Zenject;

namespace GameFields.Persons.LookCardMenues
{
    public class LookCardMenuSeatPanelRoot : TowerAttackMonoBehaviour, ICompletable, IWorkable<LookCardMenuSeatPanelRootActivateData>, IAutomaticFillComponents
    {
        [SerializeField] private LookCardMenuSeatPanel _seatPanelTemplate;
        [SerializeField] private LookCardMenuSeatPanelContainer _seatPanelContainer;
        [SerializeField] private LookCardMenuSeatPanelRightSwitch _rightSwitch;
        [SerializeField] private LookCardMenuSeatPanelLeftSwitch _leftSwitch;
        //[SerializeField, Min(0)] private int _startCountPanels = 5;
        [SerializeField] private StoneFrame _stoneFrame;

        private readonly List<LookCardMenuSeatPanel> _seatPanels = new List<LookCardMenuSeatPanel>();

        //private CardDescription _description;
        private BigCardRoot _bigCardRoot;
        private int _currentPanelIndex;
        private int _currentMaxIndex;

        private ScreenRoot _screenRoot;
        private bool _screenChangeMode = false;
        private LookCardMenuSeatPanelRootActivateData _currentData;
        private CancellationToken _fightToken;

        private CardCapabilityDescription _cardCapabilityDescription;

        private bool _isComplete;

        public IPointerClickHandler RightSwitch => _rightSwitch;
        public IPointerClickHandler LeftSwitch => _leftSwitch;

        public bool? IsActive { get; private set; } = null;

        public bool IsComplete => _isComplete;

        [Inject]
        public void Construct(BigCardRoot bigCardRoot, ScreenRoot screenRoot,
            CardCapabilityDescription cardCapabilityDescription)
        {
            _bigCardRoot = bigCardRoot;
            _screenRoot = screenRoot;
            _cardCapabilityDescription = cardCapabilityDescription;
        }

        public void Init(CancellationToken fightToken)
        {
            //for (int i = 0; i < _startCountPanels; i++)
            //{
            //    CreatePanel();
            //}
            _fightToken = fightToken;

            _rightSwitch.Init(NextSwitch);
            _leftSwitch.Init(PreviousSwitch);
            _stoneFrame.Init();
        }

        private void OnDestroy()
        {
            _screenRoot.OnChangeResolution -= OnScreenChange;
        }

        public void Activate(LookCardMenuSeatPanelRootActivateData data)
        {
            if (_fightToken.IsCancellationRequested)
                return;

            if (IsActive == true)
                return;

            IsActive = true;

            _currentData = data;
            _screenRoot.OnChangeResolution += OnScreenChange;
            _stoneFrame.Activate();

            SetSwitchState(_rightSwitch, false);
            SetSwitchState(_leftSwitch, false);

            //_currentPanelIndex = 0;
            _currentMaxIndex = -1;

            List<Card> cards = data.Cards.ToList();

            //if (cards.Count > _seatPanels[_currentPanelIndex].MaxSeats)
            //{
            //    _rightSwitch.gameObject.SetActive(true);
            //    //lookCardMenuSeatPanelActivateData
            //}

            DestroyPanels();

            _currentPanelIndex = -1;

            while (cards.Count > 0)
            {
                IEnumerable<Card> cardsForPanel;

                _currentPanelIndex++;

                if (_currentPanelIndex >= _seatPanels.Count)
                    CreatePanel();

                if (cards.Count > _seatPanels[_currentPanelIndex].MaxSeats)
                {
                    cardsForPanel = cards.GetRange(0, _seatPanels[_currentPanelIndex].MaxSeats);
                    cards.RemoveRange(0, _seatPanels[_currentPanelIndex].MaxSeats);
                }
                else
                {
                    cardsForPanel = cards.GetRange(0, cards.Count);
                    cards.Clear();
                }

                LookCardMenuSeatPanelActivateData lookCardMenuSeatPanelActivateData = new LookCardMenuSeatPanelActivateData(cardsForPanel);

                _seatPanels[_currentPanelIndex].Activate(lookCardMenuSeatPanelActivateData);
                _seatPanels[_currentPanelIndex].gameObject.SetActive(false);
            }

            _currentMaxIndex = _currentPanelIndex;
            _currentPanelIndex = 0;

            _seatPanels[_currentPanelIndex].gameObject.SetActive(true);

            CheckSwitches();
        }

        public void Deactivate()
        {
            if (_fightToken.IsCancellationRequested)
                return;

            if (IsActive == false)
                return;

            IsActive = false;
            _isComplete = false;

            _screenRoot.OnChangeResolution -= OnScreenChange;

            if (_screenChangeMode)
            {
                _screenChangeMode = false;
                return;
            }

            _stoneFrame.Deactivate();

            foreach (LookCardMenuSeatPanel panel in _seatPanels)
            {
                panel.Deactivate();
            }

            SetSwitchState(_rightSwitch, false);
            SetSwitchState(_leftSwitch, false);

            Deactivating(_fightToken).Forget();
        }

        private void SetSwitchState(LookCardMenuSeatPanelSwitch mySwitch, bool isActive)
        {
            if (isActive)
            {
                mySwitch.gameObject.SetActive(true);
                mySwitch.Activate();
            }
            else
            {
                mySwitch.Deactivate();
                mySwitch.gameObject.SetActive(false);
            }
        }

        private async UniTask Deactivating(CancellationToken token)
        {
            await UniTask.WaitUntil(() => _seatPanels.Any(p => p.IsComplete == false) == false, cancellationToken: token);

            _isComplete = true;
        }

        private void NextSwitch()
        {
            _seatPanels[_currentPanelIndex].gameObject.SetActive(false);
            _currentPanelIndex++;

            if (_currentPanelIndex > _currentMaxIndex)
                _currentPanelIndex = _currentMaxIndex;

            _seatPanels[_currentPanelIndex].gameObject.SetActive(true);

            CheckSwitches();
        }

        private void PreviousSwitch()
        {
            _seatPanels[_currentPanelIndex].gameObject.SetActive(false);
            _currentPanelIndex--;

            if (_currentPanelIndex < 0)
                _currentPanelIndex = 0;

            _seatPanels[_currentPanelIndex].gameObject.SetActive(true);

            CheckSwitches();
        }

        //private void HideCardHelpers()
        //{
        //    _bigCardRoot.Deactivate();
        //}

        private void CheckSwitches()
        {
            _bigCardRoot.Deactivate();

            SetSwitchState(_rightSwitch, _currentPanelIndex != _currentMaxIndex);
            SetSwitchState(_leftSwitch, _currentPanelIndex > 0);


            //if (_currentPanelIndex == _currentMaxIndex)
            //{
            //    SetSwitchState(_rightSwitch, false);
            //}
            //else
            //{
            //    SetSwitchState(_rightSwitch, true);
            //}

            //if (_currentPanelIndex > 0)
            //{
            //    SetSwitchState(_leftSwitch, true);
            //}
            //else
            //{
            //    SetSwitchState(_leftSwitch, false);
            //}
        }

        private void CreatePanel()
        {
            LookCardMenuSeatPanel lookCardMenuSeatPanel = Instantiate(_seatPanelTemplate, _seatPanelContainer.GetTransform());
            _seatPanels.Add(lookCardMenuSeatPanel);
            lookCardMenuSeatPanel.Init(_bigCardRoot, _cardCapabilityDescription);
        }

        private void DestroyPanels()
        {
            if (_seatPanels.Count > 0)
            {
                foreach (LookCardMenuSeatPanel panel in _seatPanels)
                {
                    Destroy(panel.gameObject);
                }

                _seatPanels.Clear();
            }
        }

        private void OnScreenChange()
        {
            _screenChangeMode = true;
            Deactivate();
            Activate(_currentData);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(LookCardMenuSeatPanelRoot))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineLookCardMenuSeatPanelContainer(),
                DefineLookCardMenuSeatPanelRightSwitch(),
                DefineLookCardMenuSeatPanelLeftSwitch(),
                DefineStoneFrame()
            };

            return list;
        }

        [ContextMenu(nameof(DefineLookCardMenuSeatPanelContainer))]
        private ComponentAttachInfo DefineLookCardMenuSeatPanelContainer()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _seatPanelContainer, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineLookCardMenuSeatPanelRightSwitch))]
        private ComponentAttachInfo DefineLookCardMenuSeatPanelRightSwitch()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _rightSwitch, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineLookCardMenuSeatPanelLeftSwitch))]
        private ComponentAttachInfo DefineLookCardMenuSeatPanelLeftSwitch()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _leftSwitch, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineStoneFrame))]
        private ComponentAttachInfo DefineStoneFrame()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _stoneFrame, ComponentLocationTypes.InChildren);
        }
        #endregion
    }
}