using System.Runtime.CompilerServices;
using Leopotam.EcsLite;
using UnityEngine;

namespace LeoEcsPhysics
{
    public sealed class EcsPhysicsEvents
    {
        private readonly EcsWorld _world;

        public EcsPhysicsEvents(EcsWorld world)
        {
            _world = world;
        }

        public void RegisterTriggerEnterEvent(GameObject senderGameObject, Collider collider)
        {
            ref var eventComponent = ref AddEvent<OnTriggerEnterEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
        }

        public void RegisterTriggerStayEvent(GameObject senderGameObject, Collider collider)
        {
            ref var eventComponent = ref AddEvent<OnTriggerStayEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
        }

        public void RegisterTriggerExitEvent(GameObject senderGameObject, Collider collider)
        {
            ref var eventComponent = ref AddEvent<OnTriggerExitEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
        }

        public void RegisterCollisionEnterEvent(GameObject senderGameObject, Collider collider, ContactPoint firstContactPoint, Vector3 relativeVelocity)
        {
            ref var eventComponent = ref AddEvent<OnCollisionEnterEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
            eventComponent.firstContactPoint = firstContactPoint;
            eventComponent.relativeVelocity = relativeVelocity;
        }

        public void RegisterCollisionStayEvent(GameObject senderGameObject, Collider collider, ContactPoint firstContactPoint, Vector3 relativeVelocity)
        {
            ref var eventComponent = ref AddEvent<OnCollisionStayEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
            eventComponent.firstContactPoint = firstContactPoint;
            eventComponent.relativeVelocity = relativeVelocity;
        }

        public void RegisterCollisionExitEvent(GameObject senderGameObject, Collider collider, Vector3 relativeVelocity)
        {
            ref var eventComponent = ref AddEvent<OnCollisionExitEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
            eventComponent.relativeVelocity = relativeVelocity;
        }

        public void RegisterControllerColliderHitEvent(GameObject senderGameObject, Collider collider, Vector3 hitNormal, Vector3 moveDirection)
        {
            ref var eventComponent = ref AddEvent<OnControllerColliderHitEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider = collider;
            eventComponent.hitNormal = hitNormal;
            eventComponent.moveDirection = moveDirection;
        }

        public void RegisterCollisionEnter2DEvent(GameObject senderGameObject, Collider2D collider2D, ContactPoint2D firstContactPoint2D, Vector2 relativeVelocity)
        {
            ref var eventComponent = ref AddEvent<OnCollisionEnter2DEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider2D = collider2D;
            eventComponent.firstContactPoint2D = firstContactPoint2D;
            eventComponent.relativeVelocity = relativeVelocity;
        }

        public void RegisterCollisionStay2DEvent(GameObject senderGameObject, Collider2D collider2D, ContactPoint2D firstContactPoint2D, Vector2 relativeVelocity)
        {
            ref var eventComponent = ref AddEvent<OnCollisionStay2DEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider2D = collider2D;
            eventComponent.firstContactPoint2D = firstContactPoint2D;
            eventComponent.relativeVelocity = relativeVelocity;
        }

        public void RegisterCollisionExit2DEvent(GameObject senderGameObject, Collider2D collider2D, Vector2 relativeVelocity)
        {
            ref var eventComponent = ref AddEvent<OnCollisionExit2DEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider2D = collider2D;
            eventComponent.relativeVelocity = relativeVelocity;
        }

        public void RegisterTriggerEnter2DEvent(GameObject senderGameObject, Collider2D collider2D)
        {
            ref var eventComponent = ref AddEvent<OnTriggerEnter2DEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider2D = collider2D;
        }

        public void RegisterTriggerStay2DEvent(GameObject senderGameObject, Collider2D collider2D)
        {
            ref var eventComponent = ref AddEvent<OnTriggerStay2DEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider2D = collider2D;
        }

        public void RegisterTriggerExit2DEvent(GameObject senderGameObject, Collider2D collider2D)
        {
            ref var eventComponent = ref AddEvent<OnTriggerExit2DEvent>();
            eventComponent.senderGameObject = senderGameObject;
            eventComponent.collider2D = collider2D;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ref T AddEvent<T>() where T : struct
        {
            return ref _world.GetPool<T>().Add(_world.NewEntity());
        }
    }
}
