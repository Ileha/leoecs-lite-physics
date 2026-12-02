using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnCollisionStay2DChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnCollisionStay2D(Collision2D other)
        {
            _events.RegisterCollisionStay2DEvent(gameObject, other.collider, other.GetContact(0), other.relativeVelocity);
        }
    }
}