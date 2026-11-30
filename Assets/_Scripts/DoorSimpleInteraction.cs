using UnityEngine;

namespace _Scripts
{
    public class DoorSimpleInteraction : MonoBehaviour
    {
        private HingeJoint _hingeJoint;

        [SerializeField] private DoorLock _doorLock;
        private DoorKnob[] _doorKnobs;

        private bool _isOpen = false;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _hingeJoint = GetComponent<HingeJoint>();
            _doorKnobs = GetComponentsInChildren<DoorKnob>();
        }
        
        public void ToggleDoor()
        {
            if (_doorLock == null || (_doorLock != null && !_doorLock.isLocked))
            {
                foreach (DoorKnob doorKnob in _doorKnobs)
                {
                    doorKnob.isInteracting = true;
                    doorKnob.LatchBolt_Unlock();
                }
                JointMotor motor = _hingeJoint.motor;
                JointSpring spring = _hingeJoint.spring;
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
