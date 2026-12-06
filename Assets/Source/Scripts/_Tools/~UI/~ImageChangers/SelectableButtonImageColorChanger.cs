namespace Tools.UI.ImageChangers
{
    public class SelectableButtonImageColorChanger : ButtonImageColorChanger, ISelectableButtonImageChanger
    {
        public void OnPointerClick()
        {
            CheckThisIsAlive();

            CurrentColor = Image.color;
        }

        public void OnEnterClick()
        {
            CheckThisIsAlive();

            Image.color = ClickColor;
        }

        public void OnExitClick()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
        }

        public override void OnPointerEnter()
        {
            CheckThisIsAlive();

            Image.color = SelectColor;
        }

        public override void OnPointerExit()
        {
            CheckThisIsAlive();

            Image.color = CurrentColor;
        }
    }
}