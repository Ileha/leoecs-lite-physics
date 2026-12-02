using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnTriggerExitChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnTriggerExit(Collider other)
        {
            _events.RegisterTriggerExitEvent(gameObject, other);
        }
    }
}