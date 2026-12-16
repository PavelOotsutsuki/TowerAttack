using System.Collections.Generic;
using Cards.Views;
using Cysharp.Threading.Tasks;
using TMPro;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.UI;

namespace GameFields.Histories
{
    public class HistoryMenu : TowerAttackMonoBehaviour, IWorkable, ICompletable, IHistoryInputType, IAutomaticFillComponents
    {
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private HistoryCardWatcher _historyCardWatcher;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private bool _isCardAsNumber = false;

        private HistoryRoot _historyRoot;
        private ReadOnlyRectTransform _RORectTransform;

        private bool _isComplete;

        public bool IsCardAsNumber { get { CheckThis(); return _isCardAsNumber; } }
        public bool? IsActive { get; private set; } = null;
        public bool IsComplete { get { CheckThis(); return _isComplete; } }

        public void Init(HistoryRoot historyRoot, CardViewService cardViewService)
        {
            StartInit();

            gameObject.SetActive(false);
            _isComplete = true;
            IsActive = false;
            _canvasGroup.blocksRaycasts = true;

            _historyRoot = historyRoot;

            _RORectTransform = new ReadOnlyRectTransform(_rectTransform);

            _historyCardWatcher.Init(cardViewService, _RORectTransform, _historyRoot);

            _label.text = _historyRoot.GetHistoryList(_isCardAsNumber);

            _historyRoot.OnChangedByText -= SetText;
            _historyRoot.OnChangedByText += SetText;

            _historyRoot.OnChangedWithoutText -= ChangeScrollSize;
            _historyRoot.OnChangedWithoutText += ChangeScrollSize;
        }

        protected override void OnBeforeDestroy()
        {
            _historyRoot.OnChangedByText -= SetText;
            _historyRoot.OnChangedWithoutText -= ChangeScrollSize;

            _RORectTransform.Dispose();

            _rectTransform = null;
            _historyCardWatcher = null;
            _canvasGroup = null;
            _label = null;
            _scrollRect = null;

            _historyRoot = null;
            _RORectTransform = null;

            base.OnBeforeDestroy();
        }

        private void SetText(string msg)
        {
            CheckThis();

            _label.text = msg;
        }

        public void OnDestroy()
        {
            _historyRoot.OnChangedByText -= SetText;
            _historyRoot.OnChangedWithoutText -= ChangeScrollSize;
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true || _isComplete == false)
                return;

            _isComplete = false;
            IsActive = true;

            gameObject.SetActive(true);

            Activating().Forget();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false || _isComplete == false)
                return;

            IsActive = false;
            _isComplete = false;

            Deactivating();
        }

        private async UniTask Activating()//CancellationToken token)
        {
            //_currentTimeScale = Time.timeScale;
            //Time.timeScale = 0;
            await UniTask.NextFrame();

            float height = _label.preferredHeight;
            //Debug.Log($"height = {height}");

            RectTransform content = _scrollRect.content;
            RectTransform scrollRect = _scrollRect.transform as RectTransform; // Хуйня, но вроде и серилизовать её тоже хуйня

            //Debug.Log($"content.offsetMax.x = {content.offsetMax.x}");

            content.sizeDelta = new Vector2(content.offsetMax.x * (-1f), height);
            //Debug.Log($"content.sizeDelta = {content.sizeDelta}");

            //Debug.Log($"scrollRect.rect.height = {scrollRect.rect.height}");
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, scrollRect.rect.height);
            //Debug.Log($"content.anchoredPosition = {content.anchoredPosition}");
            _scrollRect.verticalScrollbar.Select();

            _isComplete = true;
        }

        private void ChangeScrollSize()
        {
            CheckThis();

            if (IsActive == true)
            {
                float height = _label.preferredHeight;
                //Debug.Log($"height = {height}");

                RectTransform content = _scrollRect.content;
                RectTransform scrollRect = _scrollRect.transform as RectTransform; // Хуйня, но вроде и серилизовать её тоже хуйня

                //Debug.Log($"content.offsetMax.x = {content.offsetMax.x}");

                content.sizeDelta = new Vector2(content.offsetMax.x * (-1f), height);
                //Debug.Log($"content.sizeDelta = {content.sizeDelta}");

                //Debug.Log($"scrollRect.rect.height = {scrollRect.rect.height}");
                content.anchoredPosition = new Vector2(content.anchoredPosition.x, scrollRect.rect.height);
            }
        }

        private void Deactivating()
        {
            _historyCardWatcher.DeactivateOverview();

            gameObject.SetActive(false);

            _isComplete = true;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(HistoryMenu))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineRectTransform(),
                DefineHistoryCardWatcher(),
                DefineCanvasGroup(),
                DefineTMP_Text(),
                DefineScrollRect()
            };

            return list;
        }

        [ContextMenu(nameof(DefineRectTransform))]
        private ComponentAttachInfo DefineRectTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _rectTransform, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineHistoryCardWatcher))]
        private ComponentAttachInfo DefineHistoryCardWatcher()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _historyCardWatcher, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineCanvasGroup))]
        private ComponentAttachInfo DefineCanvasGroup()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _canvasGroup, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineTMP_Text))]
        private ComponentAttachInfo DefineTMP_Text()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _label, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineScrollRect))]
        private ComponentAttachInfo DefineScrollRect()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _scrollRect, ComponentLocationTypes.InChildren);
        }
        #endregion 
    }
}