using Tools;
using Tools.InputSettings;

namespace Menues
{
    public abstract class MenuButtonsPanel : TowerAttackMonoBehaviour, IWorkable, IFocusedButtonEnterHandler
    {
        public bool? IsActive { get; protected set; } = null;

        public virtual void Activate()
        {
            CheckThisIsAlive();

            if (IsActive == true)
                return;

            IsActive = true;
            gameObject.SetActive(true);
        }

        public virtual void Deactivate()
        {
            CheckThisIsAlive();

            if (IsActive == false)
                return;

            IsActive = false;
            gameObject.SetActive(false);
        }

        public abstract void OnDownArrow();
        public abstract void OnEnterPress();
        public abstract void OnUpArrow();
        public abstract void OnLeftArrow();
        public abstract void OnRightArrow();
    }
}