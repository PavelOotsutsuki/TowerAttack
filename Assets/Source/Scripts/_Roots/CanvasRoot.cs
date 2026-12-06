using System.Collections.Generic;
using System.Linq;
using Tools.Settings;
using Tools.Utils.FillComponents;
using UnityEngine;
using Tools;
using UnityEngine.UI;

namespace Roots
{
    public class CanvasRoot : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private CanvasScaler[] _allCanvasScalers;
        //[SerializeField] private Vector2 _defaultReferenceResolution = new Vector2(1920f, 1080f);

        public void Init()
        {
            StartInit();

            SetReferenceResolution(_allCanvasScalers);
        }

        protected override void OnBeforeDestroy()
        {
            _allCanvasScalers = null;
            
            base.OnBeforeDestroy();
        }

        private void SetReferenceResolution(IEnumerable<CanvasScaler> canvasScalers)
        {
            if (canvasScalers != null)
                if (canvasScalers.Count() > 0)
                    foreach (CanvasScaler canvasScaler in canvasScalers)
                    {
                        canvasScaler.referenceResolution = GameSettings.CanvasReferenceResolution;
                    }
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(CanvasRoot))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineAllCanvasScalers()
            };

            return list;
        }

        [ContextMenu(nameof(DefineAllCanvasScalers))]
        private ComponentAttachInfo DefineAllCanvasScalers()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _allCanvasScalers, true);
        }
        #endregion
    }
}