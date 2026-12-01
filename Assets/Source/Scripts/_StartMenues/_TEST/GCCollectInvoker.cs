using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Tools.UI;

namespace StartMenues
{
    public class GCCollectInvoker : SelectableButton
    {
        public void OnClick()
        {
            GC.Collect();
            Debug.Log("Доп GC.Collect()");
        }

        public void OnEnable()
        {
            base.Init();
            base.BaseActivate();

            //OnEnterClick(); //Пока тестирую включаю по дефотлу ускорение
        }

        protected override void OnEnterClick()
        {
            base.OnEnterClick();

            OnClick();
        }

        protected override void OnExitClick()
        {
            base.OnExitClick();

            OnClick();
        }

    }
}