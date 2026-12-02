using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnTriggerExit2DChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnTriggerExit2D(Collider2D other)
        { 
            _events.RegisterTriggerExit2DEvent(gameObject, other);
        }
    }
}