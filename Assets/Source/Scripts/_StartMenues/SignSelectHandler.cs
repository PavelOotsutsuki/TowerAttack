using System;
using System.Collections.Generic;
using System.Linq;
using Tools;
using Tools.InputSettings;
using Tools.UI;
using Tools.UI.Extendeds;
using UnityEngine.EventSystems;
using ISelectHandler = Menues.ISelectHandler;

namespace StartMenues
{
    public abstract class SignSelectHandler : TowerAttackDisposableClass, ISelectHandler
    {
        private List<ExtendedTMP_InputField> _subscribed; // readonly
        private IReadOnlyDictionary<object, NextFocusData> _allFocusableDictionary; // readonly
        private List<object> _allFocusableList; // readonly

        private object _currentFocused;

        public SignSelectHandler(IReadOnlyDictionary<object, NextFocusData> allFocusableDictionary)
        {
            _subscribed = new List<ExtendedTMP_InputField>();
            _allFocusableList = new List<object>();

            _allFocusableDictionary = allFocusableDictionary;

            foreach (object focusable in allFocusableDictionary.Keys)
            {
                if (focusable is ExtendedTMP_InputField inputField)
                    SubscribeFocused(inputField);

                _allFocusableList.Add(focusable);
            }

            _currentFocused = null;
        }

        protected override void OnDispose()
        {
            UnsubscribeFocused();

            _subscribed = null;
            _allFocusableDictionary = null;
            _allFocusableList = null;
            _currentFocused = null;

            base.OnDispose();
        }

        public void Activate()
        {
            CheckThis();

            Select(_allFocusableList[0]);
        }

        public void OnEnterPress()
        {
            CheckThis();

            if (_currentFocused == null)
                return;

            switch (_currentFocused)
            {
                case ExtendedTMP_InputField:

                    int index = _allFocusableList.IndexOf(_currentFocused);

                    index++;

                    if (index >= _allFocusableList.Count)
                        index = 0;

                    Select(_allFocusableList[index]);
                    break;
                case ConfirmableFocusableButton confirmableFocusableButton:
                    confirmableFocusableButton.OnPointerClick(null);
                    break;
                default:
                    throw new Exception("Нажимаешь Enter на что-то непонятное");
            }
        }

        public void OnDownArrow()
        {
            CheckThis();

            OnArrow(InputSideType.OnDown);
        }

        public void OnUpArrow()
        {
            CheckThis();

            OnArrow(InputSideType.OnUp);
        }

        public void OnLeftArrow()
        {
            CheckThis();

            OnArrow(InputSideType.OnLeft);
        }

        public void OnRightArrow()
        {
            CheckThis();

            OnArrow(InputSideType.OnRight);
        }

        public void SetFocused(ConfirmableFocusableButton focused)
        {
            CheckThis();

            if (_currentFocused == focused)
                return;

            if (_allFocusableDictionary.ContainsKey(focused) == false)
                throw new Exception("Ну и какого хера ты пытаешься зафокусить неподвластную тебе ConfirmableFocusableButton???");

            UnfocuseCurrent();

            _currentFocused = focused;

            focused.PointerDisableSettingsRoot.OnPointerExit.Disable();
        }

        public void SetFocused(ExtendedTMP_InputField inputField)
        {
            CheckThis();

            if (_currentFocused == inputField)
                return;

            if (_allFocusableDictionary.ContainsKey(inputField) == false)
                throw new Exception("Ну и какого хера ты пытаешься зафокусить неподвластную тебе TMP_InputField???");

            UnfocuseCurrent();

            _currentFocused = inputField;
        }

        private void OnArrow(InputSideType inputSideType)
        {
            if (_currentFocused == null)
                return;

            if (_allFocusableDictionary.ContainsKey(_currentFocused) == false)
                throw new Exception("Ну и какого хера у тебя _currentFocusedButton вне словаря???");

            NextFocusData nextFocusData = _allFocusableDictionary[_currentFocused];

            if (nextFocusData == null)
                return;

            object OnSide = nextFocusData.GetSide(inputSideType);

            if (OnSide == null)
                return;

            Select(OnSide);
        }

        private void Select(object selectableObject)
        {
            UnfocuseCurrent();

            switch (selectableObject)
            {
                case ExtendedTMP_InputField inputField:
                    inputField.OnPointerClick(new PointerEventData(EventSystem.current));
                    break;
                case ConfirmableFocusableButton confirmableFocusableButton:
                    confirmableFocusableButton.OnPointerEnter(null);
                    break;
                default:
                    throw new Exception("Select неизвестного типа: " + selectableObject.GetType());
            }

            _currentFocused = selectableObject;
        }

        private void UnfocuseCurrent()
        {
            EventSystem.current.SetSelectedGameObject(null);

            if (_currentFocused != null)
            {
                switch (_currentFocused)
                {
                    case ExtendedTMP_InputField TMP_InputField:
                        TMP_InputField.DeactivateInputField();
                        break;
                    case ConfirmableFocusableButton focusable:
                        focusable.PointerDisableSettingsRoot.OnPointerExit.Enable();
                        focusable.OnPointerExit(null);
                        break;
                    default:
                        throw new Exception("Переданный Focusable не TMP_InputField и не ConfirmableFocusableButton: " + _currentFocused.GetType());
                }

                _currentFocused = null;
            }

            foreach (ExtendedTMP_InputField focusableKey in _allFocusableList.Where(f => f is ExtendedTMP_InputField))
            {
                focusableKey.DeactivateInputField();
            }
        }

        private void SubscribeFocused(ExtendedTMP_InputField inputField)
        {
            inputField.OnPointerClickEvent -= SetFocused;
            inputField.OnPointerClickEvent += SetFocused;

            if (_subscribed.Contains(inputField) == false)
                _subscribed.Add(inputField);
        }

        private void UnsubscribeFocused()
        {
            foreach (ExtendedTMP_InputField inputField in _subscribed)
                inputField.OnPointerClickEvent -= SetFocused;

            _subscribed.Clear();
        }
    }
}