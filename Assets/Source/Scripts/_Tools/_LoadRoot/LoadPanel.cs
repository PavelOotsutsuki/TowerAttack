namespace Tools.Loads
{
    internal class LoadPanel : TowerAttackMonoBehaviour, IWorkable
    {
        public bool? IsActive { get; private set; } = null;

        public void Init()
        {
            StartInit();

            gameObject.SetActive(false);
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            gameObject.SetActive(false);
        }
    }
}