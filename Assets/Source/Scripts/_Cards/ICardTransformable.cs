using Cards.Views;
using Tools;
using Tools.Utils.Movements;
using UnityEngine;
using Tools;

namespace Cards
{
    public interface ICardTransformable : IReadOnlyRectTransformable
    {
        public Movement CardMovement {get;}
        public Vector3 DefaultScaleVector { get; }

        public void SetSide(SideType sideType);
        public void SetActiveInteraction(bool isActive);
    }
}