using System.Threading;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons.Towers;
using Tools;

namespace GameFields.Persons.EffectHandlers
{
    public class FalsePrinceEffectHandler : TowerAttackDisposableClass
    {
        private ICopyCardCreator _towerCopyCardCreator; // readonly
        private ICardSeatable _deck; // readonly
        private readonly CancellationToken _fightToken;

        public FalsePrinceEffectHandler(ICopyCardCreator towerCopyCardCreator, ICardSeatable deck, CancellationToken fightToken)
        {
            _towerCopyCardCreator = towerCopyCardCreator;
            _deck = deck;
            _fightToken = fightToken;
        }

        protected override void OnDispose()
        {
            _towerCopyCardCreator = null;
            _deck = null;
            
            base.OnDispose();
        }

        public void Activate(CallbackHandler callbackHandler)
        {
            CheckThis();

            Activating(callbackHandler, _fightToken).Forget();
        }

        private async UniTask Activating(CallbackHandler callbackHandler, CancellationToken token)
        {
            Card createdCard = null; 

            _towerCopyCardCreator.CreateCopyCard((card) => createdCard = card);

            await UniTask.WaitUntil(() => createdCard != null, cancellationToken: token);
            await UniTask.WaitForSeconds(1f, cancellationToken: token);

            _deck.SeatCard(createdCard);
            await UniTask.WaitForSeconds(0.2f, cancellationToken: token);

            callbackHandler.Complete();
        }
    }
}