using System;
using Tools;
using UnityEngine;

namespace GameFields.EndFights
{
    public class ExitFightMenu : TowerAttackMonoBehaviour, IActivatable //IActivatable<ExitFightMenuActivateData>//, IPointerClickHandler
    {
        //private SwitchRootPanel _startEndGamePanel;
        // [Inject] private DBRoot _dBRoot;

        private bool IsActive { get; set; } = false;

        private Action _onDestroyPrefab;
        // private ExitFightMenuActivateData _data;

        //[Inject]
        //private void Construct(SwitchRootPanel startEndGamePanel)
        //{
        //    _startEndGamePanel = startEndGamePanel;
        //}

        public void Init(Action onDestroyPrefab)
        {
            _onDestroyPrefab = onDestroyPrefab;

            Deactivate();
        }

        protected override void OnBeforeDestroy()
        {
            _onDestroyPrefab = null;

            base.OnBeforeDestroy();
        }

        public void Update()
        {
            if (Input.anyKeyDown)
            {
                //Deactivating(this.destroyCancellationToken).Forget();
                Deactivating();
            }
        }

        //public void OnPointerClick(PointerEventData eventData)
        //{
        //    StartCoroutine(Ending());
        //}

        // public void Activate(ExitFightMenuActivateData data)
        // {
        //     if (IsActive == true)
        //         return;

        //     IsActive = true;
        //     _data = data;

        //     gameObject.SetActive(true);
        // }
        public void Activate()
        {
            if (IsActive == true)
                return;

            IsActive = true;

            gameObject.SetActive(true);
        }

        private void Deactivate()
        {
            gameObject.SetActive(false);
        }

        //private async UniTask Deactivating(CancellationToken token)
        //{
        //    if (IsActive == false)
        //        return;

        //    IsActive = false;

        //    Deactivate();

        //    //await _dBRoot.FinishFightWithBot(_data.IsWin, token);

        //    _onDestroyPrefab?.Invoke();
        //}

        private void Deactivating()
        {
            if (IsActive == false)
                return;

            IsActive = false;

            Deactivate();

            //await _dBRoot.FinishFightWithBot(_data.IsWin, token);

            _onDestroyPrefab?.Invoke();
        }


        //private IEnumerator Ending()
        //{
        //    _startEndGamePanel.Show();

        //    yield return new WaitUntil(() => _startEndGamePanel.IsComplete);

        //    //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        //    _onDestroyPrefab?.Invoke();
        //    //SceneManager.LoadScene("StartMenu");
        //    //Application.Quit();
        //}
    }
}