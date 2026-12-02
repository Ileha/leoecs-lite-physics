using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnControllerColliderHitChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            _events.RegisterControllerColliderHitEvent(gameObject, hit.collider, hit.normal, hit.moveDirection);
        }
    }
}