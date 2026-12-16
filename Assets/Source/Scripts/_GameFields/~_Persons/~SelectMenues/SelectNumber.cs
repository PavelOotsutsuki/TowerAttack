using System.Collections.Generic;
using System.Threading;
using TMPro;
using Tools;
using Tools.UI;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.UI;

namespace GameFields.Persons.SelectMenues
{
    public class SelectNumber : SelectableButton, ISelectNumber, IWorkable<SelectNumberActivateData>
    {
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Image _image;
        [SerializeField] private Color _errorColor;
        [SerializeField] private Color _successColor;
        [SerializeField] private Color _curseColor;
        [SerializeField] private SelectNumberAnimator _animator;

        private Color _choiceColor;

        //private Color? _blockColor;
        private SelectNumberClickHandler _clickHandler;
        private Dictionary<NumberAnimationType, Color> _blockColors;

        public int Number { get; private set; }
        //public bool IsClickable => CanvasGroup.blocksRaycasts;
        public float AnimationDuration { get { CheckThis(); return _animator.AnimationDuration; } }

        public void Init(int number, Vector3 position, Vector2 size)
        {
            base.Init();

            Number = number;

            _choiceColor = _errorColor;
            //_blockColor = NormalColor;

            _blockColors = new Dictionary<NumberAnimationType, Color>()
            {
                { NumberAnimationType.Error, _errorColor },
                { NumberAnimationType.Success, _successColor },
                { NumberAnimationType.Choice, _choiceColor },
                { NumberAnimationType.Curse, _curseColor }
            };

            _rectTransform.sizeDelta = size;
            _rectTransform.SetLocalPositionAndRotation(position, Quaternion.identity);
            _text.text = Number.ToString();

            _animator.Init();
        }

        protected override void OnBeforeDestroy()
        {
            _rectTransform = null;
            _text = null;
            _image = null;
            _animator = null;
            _clickHandler = null;
            _blockColors = null;

            base.OnBeforeDestroy();
        }

        public void Activate(SelectNumberActivateData data)
        {
            CheckThis();

            base.BaseActivate();

            _clickHandler = data.SelectNumberClickHandler;

            if (data.NumberAnimationType is not null)
            {
                SetDisableView(_blockColors[data.NumberAnimationType.Value]);
            }

            _animator.Activate(data.SelectNumberAnimatorActivateData);
        }

        public void Deactivate()
        {
            CheckThis();

            base.BaseDeactivate();

            _clickHandler = null;
            _animator.Deactivate();
        }

        public void Disable()
        {
            CheckThis();

            SetDisableView(_errorColor);
            //_animator.Deactivate();
        }

        public void SetChoice(NumberAnimationType numberAnimationType, CancellationToken token)
        {
            CheckThis();

            SetDisableView(_blockColors[numberAnimationType]);

            _animator.PlayAnimation(numberAnimationType, token);

            //switch (numberAnimationType)
            //{
            //    case NumberAnimationType.Success:
            //        break;
            //    case NumberAnimationType.Error:
            //        break;
            //    case NumberAnimationType.Choice:
            //        break;
            //    default:
            //        throw new NullReferenceException("Неизвестный NumberAnimationType: " + numberAnimationType);
            //}
        }

        //public void SuccessChoice()
        //{
        //    SetDisableView(_successColor);
        //    //_confirmableNumbers.Add(this);

        //    _animator.PlaySuccessAnimation();
        //}

        //public void ErrorChoice()
        //{
        //    SetDisableView(_errorColor);
        //    //_confirmableNumbers.Add(this);

        //    _animator.PlayErrorAnimation();
        //}

        //private Color _currColor;

        //public void Update()
        //{
        //    if (Number == 1)
        //    {
        //        if (_currColor != _image.color)
        //        {
        //            Debug.Log("COLOR: " + _image.color);
        //            _currColor = _image.color;
        //        }
        //    }
        //}

        private void SetDisableView(Color color)
        {
            //_blockColor = color;
            CanvasGroup.blocksRaycasts = false;
            _image.color = color;
        }

        public override bool CanBeClicked()
        {
            CheckThis();

            return base.CanBeClicked() && _clickHandler.CanBeClicked(this);
        }

        protected override void OnEnterClick()
        {
            base.OnEnterClick();

            _clickHandler.OnEnterClick();
        }

        protected override void OnExitClick()
        {
            base.OnExitClick();

            _clickHandler.OnExitClick();
        }

        #region AutomaticFillComponents

        [ContextMenu(nameof(DefineAllComponents) + nameof(SelectNumber))]
        public override List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineRectTransform(),
                DefineImage(),
                DefineText(),
                DefineAttackNumberAnimator()
            };

            list.AddRange(base.DefineAllComponents());

            return list;
        }

        [ContextMenu(nameof(DefineRectTransform))]
        private ComponentAttachInfo DefineRectTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _rectTransform, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineRectTransform))]
        private ComponentAttachInfo DefineImage()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _image, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineText))]
        private ComponentAttachInfo DefineText()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _text, ComponentLocationTypes.InThisElseChildren);
        }

        [ContextMenu(nameof(DefineAttackNumberAnimator))]
        private ComponentAttachInfo DefineAttackNumberAnimator()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _animator, ComponentLocationTypes.InChildren);
        }

        #endregion
    }
}