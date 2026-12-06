using UnityEngine;

namespace Tools
{
    public class ReadOnlyRectTransform : ReadOnlyTransform
    {
        private RectTransform _rectTransform; // readonly

        public ReadOnlyRectTransform(RectTransform rectTransform) : base(rectTransform)
        {
            _rectTransform = rectTransform;
        }

        protected override void OnDispose()
        {
            base.OnDispose();

            _rectTransform = null;
        }

        public float GetHeight()
        {
            CheckThis();

            return _rectTransform.rect.height;
        }

        public float GetWidth()
        {
            CheckThis();

            return _rectTransform.rect.width;
        }

        public Vector2 GetRect()
        {
            CheckThis();

            return new Vector2(_rectTransform.rect.width, _rectTransform.rect.height);
        }

        public Vector2 GetSizeDelta()
        {
            CheckThis();

            return _rectTransform.sizeDelta;
        }

        public void SetSize(Vector2 size)
        {
            CheckThis();

            _rectTransform.sizeDelta = size;
        }

        public Vector2 GetRightDownAnglePosition()
        {
            CheckThis();

            Vector2 position = GetPosition();
            float sizeX = GetWidth();
            float sizeY = GetHeight();

            return new Vector2(position.x + sizeX / 2, position.y - sizeY / 2);
        }
    }
}