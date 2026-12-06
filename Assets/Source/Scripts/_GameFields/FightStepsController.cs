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
    internal class FightStepsController : IDisposable
    {
        private Queue<IFightStep> _fightSteps; // readonly
        private readonly CancellationToken _gameFieldToken;

        private IFightStep _currentStep;
        private bool _isComplete;

        private bool _isDisposed = false;
        public FightStepsController(StartFight startFight, Fight fight, EndFight endFight, CancellationToken gameFieldToken)
        {
            _isComplete = false;
            _gameFieldToken = gameFieldToken;

            _fightSteps = new Queue<IFightStep>();

            _fightSteps.Enqueue(startFight);
            _fightSteps.Enqueue(fight);
            _fightSteps.Enqueue(endFight);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogWarning($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;

            _fightSteps = null; // Не обязательно
            _currentStep = null;
        }

        public void StartStep()
        {
            if (_isDisposed)
                throw new Exception($"Объект {GetType().Name} is Disposed!");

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

                    if (_currentStep is StartFight startFight)
                    {
                        WeakReference weakRef_startFight = new WeakReference(startFight);
                        await UniTask.WaitUntil(() => _currentStep.IsComplete, cancellationToken: token);

                        UniTask.Delay(7000).ContinueWith(() =>
                        {
                            GC.Collect();

                            if (weakRef_startFight.IsAlive)
                                Debug.LogError("StartFight всё ещё жив! Кто-то держит ссылку.");
                            else
                                Debug.Log("StartFight успешно собран GC.");

                        }).Forget();
                    }
                    else
                    {
                        await UniTask.WaitUntil(() => _currentStep.IsComplete, cancellationToken: token);
                    }

                    NextStep();
                }

                Dispose();
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
        }

        private void NextStep()
        {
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