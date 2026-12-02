using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnTriggerEnterChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnTriggerEnter(Collider other)
        { 
            _events.RegisterTriggerEnterEvent(gameObject, other);
        }
    }
}
