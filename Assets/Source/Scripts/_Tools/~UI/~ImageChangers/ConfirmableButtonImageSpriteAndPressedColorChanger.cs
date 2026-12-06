namespace Tools.UI.ImageChangers
{
    public class ConfirmableButtonImageSpriteAndPressedColorChanger : ButtonImageSpriteAndPressedColorChanger, IConfirmableButtonImageChanger
    {
        public void OnPointerClick()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = ClickSprite;
            CurrentSprite = Image.sprite;
        }

        public override void OnPointerEnter()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = SelectSprite;
            CurrentSprite = SelectSprite;
        }

        public override void OnPointerExit()
        {
            CheckThisIsAlive();

            CurrentSprite = NormalSprite;
            Image.color = NormalColor;
            Image.sprite = CurrentSprite;
        }
    }
}