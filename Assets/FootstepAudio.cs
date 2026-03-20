using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class FootstepAudio : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip[] footstepSounds;
    public float stepInterval = 0.5f;

    private DynamicMoveProvider moveProvider;
    private float stepTimer;

    void Start()
    {
        moveProvider = FindObjectOfType<DynamicMoveProvider>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (moveProvider == null || audioSource == null || footstepSounds.Length == 0)
            return;

        Vector2 leftInput = Vector2.zero;
        Vector2 rightInput = Vector2.zero;

        if (moveProvider.leftHandMoveInput != null)
            leftInput = moveProvider.leftHandMoveInput.ReadValue();

        if (moveProvider.rightHandMoveInput != null)
            rightInput = moveProvider.rightHandMoveInput.ReadValue();

        Vector2 moveInput = leftInput + rightInput;
        bool isMoving = moveInput.magnitude > 0.1f;

        if (isMoving)
        {
            // ✅ Jeśli właśnie zaczęliśmy się ruszać — zagraj natychmiast
            if (stepTimer == 0f)
                PlayFootstep();

            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayFootstep()
    {
        if (footstepSounds.Length == 0) return;
        AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
        Debug.Log("Footstep sound played: " + clip.name);
        audioSource.PlayOneShot(clip);
    }
}
