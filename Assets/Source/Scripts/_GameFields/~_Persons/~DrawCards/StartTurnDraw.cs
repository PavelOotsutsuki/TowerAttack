using System;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameFields.Persons.DrawCards
{
    internal abstract class StartTurnDraw : PersonStep, IPersonObject
    {
        private readonly int _countDrawCards;
        private DrawCardRoot _drawCardRoot; // readonly
        private bool _isComplete;

        public StartTurnDraw(InteractionActivator interactionActivator, DrawCardRoot drawCardRoot,
            int countDrawCards, CancellationToken fightToken) : base(interactionActivator, fightToken)
        {
            _drawCardRoot = drawCardRoot;
            _countDrawCards = countDrawCards;
        }

        protected override void OnDispose()
        {
            _drawCardRoot = null;
            
            base.OnDispose();
        }

        public override bool IsComplete { get { CheckThis(); return _isComplete; } }

        protected override void OnStartStep()
        {
            _isComplete = false;

            DrawingCards().Forget();
        }

        private async UniTask DrawingCards()
        {
            if (Token.IsCancellationRequested)
                return;

            try
            {
                _drawCardRoot.DrawCards(_countDrawCards, Token);

                await UniTask.WaitUntil(() => _drawCardRoot.IsDrawing == false, cancellationToken: Token);

                _isComplete = true;
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
        }
    }
}