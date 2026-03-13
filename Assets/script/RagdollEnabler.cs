using UnityEngine;

public class RagdollEnabler : MonoBehaviour
{
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform RagdollRoot;
    [SerializeField] private bool StartRagdoll = false;
    public Rigidbody[] Rigidbodies;
    private CharacterJoint[] Joints;
    private Collider[] Colliders;

    [Header("Ragdoll Settings")]
    [Tooltip("Clamp ragdoll velocity so zombie doesn't fly off. Lower = less flying.")]
    public float maxRagdollVelocity = 6f; // Increased slightly from 4 for more natural physics

    [Tooltip("Drag applied to ragdoll parts to slow them down")]
    public float ragdollDrag = 2f;

    [Tooltip("Angular drag to prevent excessive spinning")]
    public float ragdollAngularDrag = 1f;

    private void Awake()
    {
        // Auto-find all ragdoll components from rig root
        if (RagdollRoot != null)
        {
            Rigidbodies = RagdollRoot.GetComponentsInChildren<Rigidbody>();
            Joints      = RagdollRoot.GetComponentsInChildren<CharacterJoint>();
            Colliders   = RagdollRoot.GetComponentsInChildren<Collider>();
        }

        if (StartRagdoll) EnableRagdoll();
        else EnableAnimator();
    }

    public void EnableRagdoll()
    {
        if (Animator != null)
            Animator.enabled = false;

        if (Joints != null)
            foreach (CharacterJoint joint in Joints)
                joint.enableCollision = true;

        if (Colliders != null)
            foreach (Collider col in Colliders)
            {
                col.enabled = true;
                col.isTrigger = false;
            }

        if (Rigidbodies != null)
            foreach (Rigidbody rb in Rigidbodies)
            {
                rb.isKinematic = false;
                rb.detectCollisions = true;
                rb.useGravity = true;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
                
                // Apply drag to slow down movement
                rb.linearDamping = ragdollDrag;
                rb.angularDamping = ragdollAngularDrag;
                
                // Clamp existing velocity
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxRagdollVelocity);
                
                // Limit max velocity (Unity 2023+)
                rb.maxLinearVelocity = maxRagdollVelocity;
            }
    }

    public void EnableAnimator()
    {
        if (Animator != null)
            Animator.enabled = true;

        if (Joints != null)
            foreach (CharacterJoint joint in Joints)
                joint.enableCollision = false;

        if (Colliders != null)
            foreach (Collider col in Colliders)
                col.enabled = false;

        if (Rigidbodies != null)
            foreach (Rigidbody rb in Rigidbodies)
            {
                rb.isKinematic = true;
                rb.detectCollisions = false;
                rb.useGravity = false;
            }
    }

    // Optional: Continuously clamp velocities while ragdoll is active
    private void FixedUpdate()
    {
        if (Animator != null && !Animator.enabled && Rigidbodies != null)
        {
            foreach (Rigidbody rb in Rigidbodies)
            {
                if (rb != null && !rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxRagdollVelocity);
                }
            }
        }
    }
}