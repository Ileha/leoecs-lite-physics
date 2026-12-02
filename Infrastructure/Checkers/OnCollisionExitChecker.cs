using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnCollisionExitChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnCollisionExit(Collision other)
        {
            _events.RegisterCollisionExitEvent(gameObject, other.collider, other.relativeVelocity);
        }
    }
}
