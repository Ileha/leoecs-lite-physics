using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnCollisionStayChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnCollisionStay(Collision other)
        {
            _events.RegisterCollisionStayEvent(gameObject, other.collider, other.GetContact(0), other.relativeVelocity);
        }
    }
}