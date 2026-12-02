using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnTriggerStay2DChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnTriggerStay2D(Collider2D other)
        { 
            _events.RegisterTriggerStay2DEvent(gameObject, other);
        }
    }
}