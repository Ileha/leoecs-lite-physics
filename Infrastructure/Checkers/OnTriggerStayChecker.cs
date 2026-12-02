using UnityEngine;
using Zenject;

namespace LeoEcsPhysics
{
    public class OnTriggerStayChecker : MonoBehaviour
    {
        [Inject] private readonly EcsPhysicsEvents _events;

        private void OnTriggerStay(Collider other)
        {
            _events.RegisterTriggerStayEvent(gameObject, other);
        }
    }
}