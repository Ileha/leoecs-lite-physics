using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnCollisionExit2DChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnCollisionExit2D(Collision2D other)
        {
            _events.RegisterCollisionExit2DEvent(gameObject, other.collider, other.relativeVelocity);
        }
    }
}
