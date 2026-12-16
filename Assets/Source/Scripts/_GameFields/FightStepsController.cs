using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFields.EndFights;
using GameFields.StartFights;
using UnityEngine;
using Tools;

namespace GameFields
{
    internal class FightStepsController : TowerAttackDisposableClass
    {
        private Queue<IFightStep> _fightSteps; // readonly
        private readonly CancellationToken _gameFieldToken;

        private IFightStep _currentStep;
        private bool _isComplete;

        public FightStepsController(StartFight startFight, Fight fight, EndFight endFight, CancellationToken gameFieldToken)
        {
            _isComplete = false;
            _gameFieldToken = gameFieldToken;

            _fightSteps = new Queue<IFightStep>();

            _fightSteps.Enqueue(startFight);
            _fightSteps.Enqueue(fight);
            _fightSteps.Enqueue(endFight);
        }

        protected override void OnDispose()
        {
            _fightSteps = null; // Не обязательно
            _currentStep = null;

            base.OnDispose();
        }

        public void StartStep()
        {
            CheckThis();

            _currentStep = _fightSteps.Dequeue();

            Starting(_gameFieldToken).Forget();
        }

        private async UniTask Starting(CancellationToken token)
        {
            try
            {
                while (_isComplete == false)
                {
                    _currentStep.StartStep();
                    await UniTask.WaitUntil(() => _currentStep.IsComplete, cancellationToken: token);

                    NextStep();
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
            // finally
            // {
            //     Dispose();
            // }
        }

        private void NextStep()
        {
            CheckThis();

            if (_fightSteps.Count > 0)
            {
                _currentStep = _fightSteps.Dequeue();
            }
            else
            {
                _isComplete = true;
            }
        }
    }
}