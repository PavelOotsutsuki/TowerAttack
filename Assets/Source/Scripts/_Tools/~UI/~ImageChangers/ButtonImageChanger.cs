using UnityEngine;
using UnityEngine.UI;

namespace Tools.UI.ImageChangers
{
    public class ButtonImageChanger : TowerAttackMonoBehaviour
    {
        [SerializeField] protected Image Image;

        protected override void OnBeforeDestroy()
        {
            Image = null;
            
            base.OnBeforeDestroy();
        }
    }
}