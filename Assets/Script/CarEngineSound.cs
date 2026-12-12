
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class CarEngineSound : MonoBehaviour
{
    [Header("Motor Sesi")]
    public AudioClip engineSound;

    [Header("Ses Ayarlari")]
    [Range(0f, 1f)]
    public float engineVolume = 0.5f;

    public float normalPitch = 1f;
    public float nitroPitch = 1.4f;

    [Header("Ses Gecisleri")]
    public float fadeSpeed = 5f;
    public float pitchChangeSpeed = 3f;

    [Header("Hareket Kontrolu")]
    public float minimumSpeed = 0.1f;

    private Rigidbody2D rb;
    private AudioSource audioSource;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        audioSource.clip = engineSound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 0f;
        audioSource.pitch = normalPitch;

        audioSource.spatialBlend = 0f;

        if (engineSound != null)
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning(
                "Motor ses dosyasi atanmamis!"
            );
        }
    }

    private void Update()
    {
        if (engineSound == null)
            return;

        float currentSpeed = rb.linearVelocity.magnitude;

        bool isMoving = currentSpeed > minimumSpeed;

        float targetVolume = isMoving
            ? engineVolume
            : 0f;

        audioSource.volume = Mathf.MoveTowards(
            audioSource.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );

        bool isUsingNitro =
            Input.GetKey(KeyCode.LeftShift) &&
            Input.GetAxisRaw("Vertical") > 0f &&
            isMoving;

        float targetPitch = isUsingNitro
            ? nitroPitch
            : normalPitch;

        audioSource.pitch = Mathf.MoveTowards(
            audioSource.pitch,
            targetPitch,
            pitchChangeSpeed * Time.deltaTime
        );
    }
}
