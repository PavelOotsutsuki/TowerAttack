using System.Threading;
using Tools;
using UnityEngine;
using Zenject;

namespace Roots
{
    public abstract class RootPrefab : TowerAttackMonoBehaviour, IWorkable, ICompletable
    {
        [SerializeField] private GameObject _prefab;

        protected GameObject CurrentGameObject;
        protected CancellationToken GameRootToken;

        private DiContainer _diContainer;
        private Container _container;

        private LocalRoot _localRoot;

        public bool? IsActive { get; private set; } = null;

        public bool IsComplete { get; protected set; }

        protected void Init(DiContainer diContainer, Container container, CancellationToken gameRootToken)
        {
            StartInit();

            IsActive = false;

            _diContainer = diContainer;
            _container = container;
            GameRootToken = gameRootToken;
        }

        protected override void OnBeforeDestroy()
        {
            _prefab = null;
            CurrentGameObject = null;
            _diContainer = null;
            _container = null;
            _localRoot = null;

            base.OnBeforeDestroy();
        }

        protected abstract void OnActivate();
        protected abstract void OnDeactivate();

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;
            IsComplete = false;

            if (CurrentGameObject == null)
            {
                CurrentGameObject = _diContainer.InstantiatePrefab(_prefab, _container.GetTransform());
                _localRoot = CurrentGameObject.GetComponent<LocalRoot>();
            }

            CurrentGameObject.SetActive(true);

            OnActivate();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            OnDeactivate();
        }

        public void ActivateInputSystem()
        {
            CheckThis();

            _localRoot.ActivateInputSystem();
        }
    }
}