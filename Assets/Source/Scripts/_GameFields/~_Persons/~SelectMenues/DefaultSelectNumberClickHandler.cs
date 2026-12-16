using Tools;

namespace GameFields.Persons.SelectMenues
{
    public class DefaultSelectNumberClickHandler : SelectNumberClickHandler
    {
        public DefaultSelectNumberClickHandler(int needForActivate, IWorkable selectButton): base(needForActivate, selectButton)
        { }

        public override bool CanBeClicked(SelectNumber currentNumber)
        {
            CheckThis();

            return true;
        }

        public override void OnEnterClick()
        {
            CheckThis();

            ActivateCounter += 1;
        }

        public override void OnExitClick()
        {
            CheckThis();
            
            ActivateCounter -= 1;
        }
    }
}