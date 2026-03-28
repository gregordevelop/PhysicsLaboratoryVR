using UnityEngine;
using Unity.XR.CoreUtils; // potrzebne dla XROrigin

[RequireComponent(typeof(CharacterController))]
public class XRPlayerGravity : MonoBehaviour
{
    public float gravity = -9.81f;
    public float fallingSpeed = 0f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.1f;

    private XROrigin xrOrigin;
    private CharacterController character;

    void Start()
    {
        xrOrigin = GetComponent<XROrigin>();
        character = GetComponent<CharacterController>();
    }

    void Update()
    {
        UpdateCharacterHeight();

        // sprawdŸ, czy gracz stoi na ziemi
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance + 0.1f, groundLayer);

        if (isGrounded)
        {
            fallingSpeed = 0f;
        }
        else
        {
            // jeœli nie stoi – dodaj grawitacjê
            fallingSpeed += gravity * Time.deltaTime;
            character.Move(Vector3.up * fallingSpeed * Time.deltaTime);
        }
    }

    void UpdateCharacterHeight()
    {
        if (xrOrigin && xrOrigin.CameraInOriginSpaceHeight > 0)
        {
            character.height = xrOrigin.CameraInOriginSpaceHeight;
            Vector3 center = transform.InverseTransformPoint(xrOrigin.Camera.transform.position);
            character.center = new Vector3(center.x, character.height / 2f, center.z);
        }
    }
}
