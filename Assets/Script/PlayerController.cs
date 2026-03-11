using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class PlayerController : MonoBehaviourPunCallbacks
{
    [SerializeField] float rotateSpeed;
    PlayerInputs inputAction;
    CharacterController controller;
    Animator animator;
    Vector2 movementInput;
    Vector3 currentMovement;
    Quaternion rotateDir;
    bool isRun, isWalk;
    PhotonView pv;
    [SerializeField] CameraFolow myCameraScript;

    void OnMovementActions(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        currentMovement.x = movementInput.x;
        currentMovement.z = movementInput.y;
        isWalk = movementInput.x != 0 || movementInput.y != 0;
    }
    private void Awake()
    {
        pv = GetComponentInParent<PhotonView>();

        if (!pv.IsMine)
        {
            Destroy(myCameraScript.gameObject);
        }

        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        inputAction = new PlayerInputs();

        inputAction.CharacterControl.Movement.started += OnMovementActions;
        inputAction.CharacterControl.Movement.performed += OnMovementActions;
        inputAction.CharacterControl.Movement.canceled += OnMovementActions;
        inputAction.CharacterControl.Run.started += OnRun;
        inputAction.CharacterControl.Run.canceled += OnRun;

        inputAction.CharacterControl.Movement.started += OnCameraMovement;
        inputAction.CharacterControl.Movement.performed += OnCameraMovement;
        inputAction.CharacterControl.Movement.canceled += OnCameraMovement;
    }
    private void OnEnable()
    {
        inputAction.CharacterControl.Enable();
    }
    private void OnDisable()
    {
        inputAction.CharacterControl.Disable();
    }

    void PlayerRotate()
    {
        if (isWalk)
        {
            rotateDir = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(currentMovement), rotateSpeed * Time.deltaTime);
            transform.rotation = rotateDir;
        }
    }

    void OnRun(InputAction.CallbackContext context)
    {
        isRun = context.ReadValueAsButton();
    }
    void AnimatiionController()
    {
        animator.SetBool("isWalk", isWalk);
        animator.SetBool("isRun", isRun);
    }

    private void Update()
    {
        if (!pv.IsMine) return;
        AnimatiionController();
        PlayerRotate();
    }

    private void FixedUpdate()
    {
        if (!pv.IsMine) return;
        controller.Move(currentMovement * Time.fixedDeltaTime);
    }

    void OnCameraMovement(InputAction.CallbackContext context)
    {
        myCameraScript.SetOffset(currentMovement);
    }

    public void Respawn()
    {
        controller.enabled = false;
        transform.position = Vector3.up;
        controller.enabled = true;
    }
}
