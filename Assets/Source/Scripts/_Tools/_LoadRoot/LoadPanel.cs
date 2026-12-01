using System;
using UnityEngine;

namespace Tools.Loads
{
    internal class LoadPanel : MonoBehaviour, IWorkable
    {
        public bool? IsActive { get; private set; } = null;

        private bool _isInit = false;

        public void Init()
        {
            if (_isInit)
                throw new Exception($"Объект {GetType().Name} уже проинициализирован!");

            _isInit = true;
            
            gameObject.SetActive(false);
        }

        public void Activate()
        {
            if (_isInit == false)
                throw new Exception($"Объект {GetType().Name} не проинициализирован!");

            if (IsActive == true)
                return;

            IsActive = true;

            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            if (_isInit == false)
                throw new Exception($"Объект {GetType().Name} не проинициализирован!");

            if (IsActive == false)
                return;

            IsActive = false;

            gameObject.SetActive(false);
        }
    }
}