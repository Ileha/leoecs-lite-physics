using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnCollisionEnter2DChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnCollisionEnter2D(Collision2D other)
        {
            _events.RegisterCollisionEnter2DEvent(gameObject, other.collider, other.GetContact(0), other.relativeVelocity);
        }
    }
}