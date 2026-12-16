using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField] private float speed = 2f;

    private CharacterController characterController;
    private InputAction moveAction;
    private InputAction crouchAction;
    private Vector2 moveValue;

    private Vector3 direction;
    private float rotationTime = 0.1f;
    private float rotationSpeed;

    private float gravity = 30f;
    private float crouchSpeed = 1.2f;
    private float crouchHeight = 0.2f;
    private float standingHeight;
    private Vector3 standingCenter; 
    private float standingRadius;
    private bool isCrouching;
    private float vecticalMovement = 0f;
    private float crouchingCameraY = -0.5f;
    private float stepSoundTime = 0f;
    private const float TIME_BEFORE_STEP_SOUND = 0.7f;
    private float volume = 0.5f;

    [SerializeField] private Transform mainCamera;
    [SerializeField] private Transform playerHead;
    [SerializeField] private PlayerLight playerLight;

    void Start()
    {
        gameManager = GameManager.Instance;
        characterController = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        crouchAction = InputSystem.actions.FindAction("Crouch");

        standingHeight = characterController.height;
        standingCenter = characterController.center; 
        standingRadius = characterController.radius;

        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    void Update()
    {
        if (gameManager.IsGamePaused() || !playerLight.IsLightAlive())
        {
            return;
        }
        moveValue = moveAction.ReadValue<Vector2>();

        BuildCrouch();
        BuildSurfaceMovement();
        BuildVerticalMovement();

        characterController.Move(direction);
    }

    private void BuildSurfaceMovement()
    {
        //https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineThirdPersonFollow.html
        //https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineInputAxisController.html
        //https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachinePanTilt.html

        direction = new Vector3(moveValue.x, 0f, moveValue.y);
        float targetAngle = mainCamera.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationSpeed, rotationTime);

        transform.rotation = Quaternion.Euler(0f, angle, 0f);

        Vector3 directionWithCamera = Quaternion.Euler(0f, mainCamera.eulerAngles.y, 0f) * direction.normalized;

        if (direction.magnitude >= 0.1f)
        {
            float tempSpeed = speed;

            if (isCrouching)
            {
                tempSpeed = crouchSpeed;
            }
            if (!characterController.isGrounded) tempSpeed /= 2;

            float originalMovementMagnitude = direction.magnitude;
            direction.x = directionWithCamera.x * tempSpeed * originalMovementMagnitude * Time.deltaTime;
            direction.z = directionWithCamera.z * tempSpeed * originalMovementMagnitude * Time.deltaTime;

            stepSoundTime += Time.deltaTime;
            if (stepSoundTime >= TIME_BEFORE_STEP_SOUND)
            {
                SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.PlayerWalk, transform.position, volume);
                stepSoundTime = 0f;
            }
        }
        else
        {
            direction = Vector3.zero;
        }
    }

    private void BuildVerticalMovement()
    {
        if (characterController.isGrounded && vecticalMovement < 0)
        {
            vecticalMovement = -2f;
        }

        vecticalMovement -= gravity * Time.deltaTime;
        direction.y = vecticalMovement * Time.deltaTime;
    }
    
    private void BuildCrouch()
    {
        //https://discussions.unity.com/t/how-do-i-crouch/526416/15
        bool wantsToCrouch = crouchAction.IsPressed();

        if (!wantsToCrouch && isCrouching)
        {
            //https://stackoverflow.com/questions/72368769/how-to-check-if-there-is-a-ceiling-above-the-player
            bool ceilingAbove = Physics.Raycast(
                transform.position,
                Vector3.up,
                standingHeight
            );

            if (ceilingAbove)
            {
                wantsToCrouch = true;
            }
        }

        if (wantsToCrouch == isCrouching)
        {
            return;
        }

        isCrouching = wantsToCrouch;

        if (isCrouching)
        {
            characterController.height = crouchHeight;
            characterController.radius = crouchHeight / 2f;

            characterController.center = new Vector3(
                standingCenter.x,
                standingCenter.y - (standingHeight / 2f) + (crouchHeight / 2f),
                standingCenter.z
            );

            playerHead.localPosition = new Vector3(
                standingCenter.x,
                crouchingCameraY,
                standingCenter.z
            );

            playerLight.transform.localPosition = new Vector3(
                standingCenter.x,
                crouchingCameraY,
                standingCenter.z
            );
        }
        else
        {
            characterController.height = standingHeight;
            characterController.radius = standingRadius;
            characterController.center = standingCenter;

            playerHead.localPosition = new Vector3(0f, 0.76f, 0f);
            playerLight.transform.localPosition = Vector3.zero;
        }
    }
}
