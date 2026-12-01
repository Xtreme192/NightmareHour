using UnityEngine;

namespace _Scripts
{
    public class DoorSimpleInteraction : MonoBehaviour
    {
        private HingeJoint _hingeJoint;
        private Rigidbody _rigidbody;

        [SerializeField] private DoorLock doorLock;

        private bool _isOpen = false;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _hingeJoint = GetComponent<HingeJoint>();
            _rigidbody = GetComponent<Rigidbody>();
        }
        
        public void ToggleDoor()
        {
            if (doorLock == null || (doorLock != null && !doorLock.isLocked))
            {
                JointMotor motor = _hingeJoint.motor;
                JointSpring spring = _hingeJoint.spring;
                if (!_isOpen)
                {
                    transform.localRotation = Quaternion.Euler(0.0f, 2.1f, 0.0f);
                    _rigidbody.constraints = RigidbodyConstraints.None;
                }
                    
                
                motor.force = 20;
                motor.targetVelocity = _isOpen ? -30 : 30; // Direction
            
                spring.targetPosition = _isOpen ? 0 : -138.32f;
            
                _hingeJoint.motor = motor;
                _hingeJoint.spring = spring;
                _hingeJoint.useMotor = true;
        
                _isOpen = !_isOpen;
            }
            
        }
    }
}
