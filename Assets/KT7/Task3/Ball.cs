
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BouncingBall : MonoBehaviour
{
    [Header("Speed Threshold")]
    public float speedThreshold = 1.5f;

    [Header("Bounce")]
    public float bounceVelocity = 5f;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color slowColor = Color.red;

    private Rigidbody rb;
    private Renderer ballRenderer;

    private bool isBelowThreshold;
    private bool isMeasuring;

    private float timeBelowThreshold;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ballRenderer = GetComponent<Renderer>();

        ballRenderer.material.color = normalColor;
    }

    private void Start()
    {
        rb.AddForce(Vector3.up * 3f, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        float speed = rb.linearVelocity.magnitude;

        if (!isBelowThreshold && speed < speedThreshold)
        {
            isBelowThreshold = true;

            ballRenderer.material.color = slowColor;

            if (!isMeasuring)
            {
                StartCoroutine(MeasureSlowTime());
            }
        }
    }

    private IEnumerator MeasureSlowTime()
    {
        isMeasuring = true;

        timeBelowThreshold = 0f;

        do
        {
            timeBelowThreshold += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();

        } while (rb.linearVelocity.magnitude < speedThreshold);

        isBelowThreshold = false;

        ballRenderer.material.color = normalColor;

        Debug.Log(
            "Время ниже порога скорости: " +
            timeBelowThreshold.ToString("F2") + " сек."
        );

        isMeasuring = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            Vector3 velocity = rb.linearVelocity;

            velocity.y = bounceVelocity;

            rb.linearVelocity = velocity;
        }
    }
}
