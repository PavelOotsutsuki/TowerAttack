namespace Tools.UI.ImageChangers
{
    public class ConfirmableButtonImageColorChanger : ButtonImageColorChanger, IConfirmableButtonImageChanger
    {
        public void OnPointerClick()
        {
            CheckThisIsAlive();

            Image.color = ClickColor;
            CurrentColor = Image.color;
        }

        public override void OnPointerEnter()
        {
            CheckThisIsAlive();

            Image.color = SelectColor;
            CurrentColor = SelectColor;
        }

        public override void OnPointerExit()
        {
            CheckThisIsAlive();

            CurrentColor = NormalColor;
            Image.color = CurrentColor;
        }
    }
}