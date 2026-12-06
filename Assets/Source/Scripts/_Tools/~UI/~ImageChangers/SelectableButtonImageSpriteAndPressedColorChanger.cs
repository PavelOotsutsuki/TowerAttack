namespace Tools.UI.ImageChangers
{
    public class SelectableButtonImageSpriteAndPressedColorChanger : ButtonImageSpriteAndPressedColorChanger, ISelectableButtonImageChanger
    {
        public void OnPointerClick()
        {
            CheckThisIsAlive();

            CurrentSprite = Image.sprite;
        }

        public void OnEnterClick()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = ClickSprite;
        }

        public void OnExitClick()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = NormalSprite;
        }

        public override void OnPointerEnter()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = SelectSprite;
        }

        public override void OnPointerExit()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = CurrentSprite;
        }
    }
}