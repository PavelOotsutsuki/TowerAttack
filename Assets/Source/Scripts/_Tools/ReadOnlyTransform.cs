using UnityEngine;

namespace Tools
{
    public class ReadOnlyTransform : TowerAttackDisposableClass
    {
        private Transform _transform; // readonly

        public ReadOnlyTransform(Transform transform)
        {
            _transform = transform;
        }

        protected override void OnDispose()
        {
            base.OnDispose();

            _transform = null;
        }

        public float GetPositionX()
        {
            CheckThis();

            return _transform.position.x;
        }

        public float GetPositionY()
        {
            CheckThis();

            return _transform.position.y;
        }

        public float GetPositionZ()
        {
            CheckThis();

            return _transform.position.z;
        }

        public Vector3 GetPosition()
        {
            CheckThis();

            return _transform.position;
        }

        public Vector3 GetLocalPosition()
        {
            CheckThis();

            return _transform.localPosition;
        }

        public Vector3 GetLocalScale()
        {
            CheckThis();

            return _transform.localScale;
        }

        public Vector3 GetRotationVector()
        {
            CheckThis();

            return _transform.rotation.eulerAngles;
        }

        public void SetParent(Transform container)
        {
            CheckThis();

            _transform.SetParent(container);
        }
    }
}