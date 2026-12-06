using UnityEngine;

namespace Tools.UI.ImageChangers
{
    public abstract class ButtonImageSpriteAndPressedColorChanger : ButtonImageChanger, IButtonImageChanger
    {
        [SerializeField] protected Color NormalColor;
        [SerializeField] protected Color PressedColor;
        [SerializeField] protected Color DisabledColor;

        [SerializeField] protected Sprite NormalSprite;
        [SerializeField] protected Sprite PressedSprite;
        [SerializeField] protected Sprite ClickSprite;
        [SerializeField] protected Sprite SelectSprite;

        protected Sprite CurrentSprite;

        protected override void OnBeforeDestroy()
        {
            NormalSprite = null;
            PressedSprite = null;
            ClickSprite = null;
            SelectSprite = null;
            CurrentSprite = null;

            base.OnBeforeDestroy();
        }

        public void OnActivate()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = NormalSprite;

            CurrentSprite = Image.sprite;
        }

        public void OnPointerDown()
        {
            CheckThisIsAlive();

            Image.color = PressedColor;
            Image.sprite = SelectSprite;
        }

        public abstract void OnPointerEnter();
        public abstract void OnPointerExit();

        public void OnPointerUp()
        {
            CheckThisIsAlive();

            Image.color = NormalColor;
            Image.sprite = CurrentSprite;
        }

        public void OnDisabled()
        {
            Image.color = DisabledColor;
            Image.sprite = CurrentSprite;
        }
    }
}