using System.Threading;
using UnityEngine;
using Tools;
using UnityEngine.UI;

namespace GameFields.Backgrounds
{
    public class BackgroundRoot : TowerAttackMonoBehaviour
    {
        [SerializeField] private BackgroundLogic1 _backgroundLogic1;
        [SerializeField] private Image _image1;
        [SerializeField] private Image _image2;

        private SmoothlyImageChanger _smoothlyImageChanger;

        public void Init(CancellationToken fightToken)
        {
            StartInit();

            _smoothlyImageChanger = new SmoothlyImageChanger(_image1, _image2);

            _backgroundLogic1.Init(_smoothlyImageChanger, fightToken);
        }

        protected override void OnBeforeDestroy()
        {
            _smoothlyImageChanger.Dispose();

            _backgroundLogic1 = null;
            _image1 = null;
            _image2 = null;
            _smoothlyImageChanger = null;

            base.OnBeforeDestroy();
        }

        public void Activate()
        {
            CheckThis();
            
            _backgroundLogic1.Activate();
        }
    }
}