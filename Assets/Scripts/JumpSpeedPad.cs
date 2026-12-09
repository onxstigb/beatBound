using UnityEngine;

public class JumpSpeedPad : MonoBehaviour
{
    [SerializeField] private float bounceForce = 15f;
    [SerializeField] private float SpeedForce = 15f;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the colliding object has a Rigidbody
        if (collision.gameObject.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            // Reset vertical velocity for a consistent bounce height
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            // Apply an instant upward force relative to the pad's orientation
            Vector3 launchImpulse = (transform.up * bounceForce) + (transform.forward * SpeedForce);
            rb.AddForce(launchImpulse, ForceMode.Impulse);
        }
    }
}