
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NitroParticleController : MonoBehaviour
{
    [Header("Particle References")]
    public ParticleSystem leftParticle;
    public ParticleSystem rightParticle;

    [Header("Settings")]
    public KeyCode nitroKey = KeyCode.LeftShift;
    public float minimumSpeed = 0.1f;

    private Rigidbody2D rb;
    private bool particlesPlaying;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        StopParticles();
    }

    private void Update()
    {
        bool pressingNitro = Input.GetKey(nitroKey);

        bool movingForward =
            Input.GetAxisRaw("Vertical") > 0f;

        bool isMoving =
            rb.linearVelocity.magnitude > minimumSpeed;

        bool shouldPlay =
            pressingNitro &&
            movingForward &&
            isMoving;

        if (shouldPlay && !particlesPlaying)
        {
            PlayParticles();
        }
        else if (!shouldPlay && particlesPlaying)
        {
            StopParticles();
        }
    }

    private void PlayParticles()
    {
        if (leftParticle != null)
            leftParticle.Play();

        if (rightParticle != null)
            rightParticle.Play();

        particlesPlaying = true;
    }

    private void StopParticles()
    {
        if (leftParticle != null)
        {
            leftParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (rightParticle != null)
        {
            rightParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        particlesPlaying = false;
    }
}
