using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnTriggerEnter2DChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnTriggerEnter2D(Collider2D other)
        { 
            _events.RegisterTriggerEnter2DEvent(gameObject, other);
        }
    }
}