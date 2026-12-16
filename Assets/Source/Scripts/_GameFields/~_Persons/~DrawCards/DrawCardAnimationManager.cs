using Tools;

namespace GameFields.Persons.DrawCards
{
    public class DrawCardAnimationManager : TowerAttackDisposableClass, IDrawCardAnimationWatcher, IFireDrawCardAnimationSetter
    {
        private SimpleDrawCardAnimation _simpleDrawCardAnimation; // readonly
        private FireDrawCardAnimation _fireDrawCardAnimation; // readonly

        private IDrawCardAnimation _currentAnimation;

        public DrawCardAnimationManager(SimpleDrawCardAnimation simpleDrawCardAnimation, FireDrawCardAnimation fireDrawCardAnimation)
        {
            _simpleDrawCardAnimation = simpleDrawCardAnimation;
            _fireDrawCardAnimation = fireDrawCardAnimation;

            SetSimpleMode();
        }

        protected override void OnDispose()
        {
            _simpleDrawCardAnimation.Dispose();
            _fireDrawCardAnimation.Dispose();

            _simpleDrawCardAnimation = null;
            _fireDrawCardAnimation = null;
            _currentAnimation = null;

            base.OnDispose();
        }

        public IDrawCardAnimation CurrentAnimation { get { CheckThis(); return _currentAnimation; } }

        public void SetFireMode()
        {
            CheckThis();

            _currentAnimation = _fireDrawCardAnimation;
        }

        public void SetSimpleMode()
        {
            CheckThis();

            _currentAnimation = _simpleDrawCardAnimation;
        }
    }
}