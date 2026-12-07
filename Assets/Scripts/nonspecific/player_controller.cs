using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class player_controller : MonoBehaviour
{
    private Animator controller;

    [Header("Cameras")]
    public Camera player_camera;
    public Camera third_person_camera;
    public KeyCode switch_camera_key = KeyCode.L;

    [Header("Movement Settings")]
    public float walk_speed;
    public float run_speed;
    public float jump_power;
    public float gravity;

    [Header("First-Person Look Settings")]
    public float look_speed = 2f;
    public float look_x_limit = 45f;

    [Header("Third-Person Camera Settings")]
    public Vector3 third_person_offset = new Vector3(0f, 1.5f, 0f);
    public float third_person_distance = 5.0f;
    public float third_person_min_pitch = -20f;
    public float third_person_max_pitch = 70f;
    public float turn_smooth_speed = 10f;

    [Header("Third-Person Wall Collision")]
    [Tooltip("Set this to everything EXCEPT your Player layer so the camera doesn't collide with yourself")]
    public LayerMask camera_collision_layers = ~0;
    public float camera_collision_radius = 0.25f;
    public float min_camera_distance = 0.6f;
    public float camera_collision_smooth = 15f;
    Vector3 move_direction = Vector3.zero;
    float rotation_x = 0;
    float tp_yaw = 0f;
    float tp_pitch = 15f;
    float current_tp_distance;
    public bool can_move = true;
    private bool is_first_person = false;
    CharacterController character_controller;

    void Start()
    {
        character_controller = GetComponent<CharacterController>();
        controller = GetComponentInChildren<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        tp_yaw = transform.eulerAngles.y;
        current_tp_distance = third_person_distance;
        SetCameraMode(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (Input.GetKeyDown(switch_camera_key))
        {
            is_first_person = !is_first_person;
            SetCameraMode(is_first_person);
        }

        #region Handles Movement
        float verticalInput = can_move ? Input.GetAxis("Vertical") : 0f;
        float horizontalInput = can_move ? Input.GetAxis("Horizontal") : 0f;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? run_speed : walk_speed;
        float movementDirectionY = move_direction.y;

        if (is_first_person)
        {
            Vector3 forward = transform.TransformDirection(Vector3.forward);
            Vector3 right = transform.TransformDirection(Vector3.right);
            move_direction = (forward * (currentSpeed * verticalInput)) + (right * (currentSpeed * horizontalInput));
        }
        else
        {
            Vector3 inputDir = new Vector3(horizontalInput, 0f, verticalInput).normalized;

            if (inputDir.magnitude >= 0.1f && third_person_camera != null)
            {
                float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + third_person_camera.transform.eulerAngles.y;
                Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turn_smooth_speed * Time.deltaTime);

                Vector3 moveDir = targetRotation * Vector3.forward;
                move_direction = moveDir * currentSpeed;
            }
            else
            {
                move_direction = Vector3.zero;
            }
        }
        #endregion

        if (controller != null)
        {
            bool isMoving = is_first_person ? (verticalInput > 0) : (Mathf.Abs(verticalInput) > 0.1f || Mathf.Abs(horizontalInput) > 0.1f);

            bool shouldRun = isMoving && isRunning;
            bool shouldWalk = isMoving && !isRunning;

            controller.SetBool("IsWalking", shouldWalk);
            controller.SetBool("IsRunning", shouldRun);
        }

        #region Handles Jumping
        if (character_controller.isGrounded)
        {
            if (movementDirectionY < 0)
                movementDirectionY = -2f;

            if (Input.GetButton("Jump") && can_move)
            {
                if (controller != null) controller.SetTrigger("Jump");
                movementDirectionY = jump_power;
            }
        }
        else
        {
            movementDirectionY -= gravity * Time.deltaTime;
        }

        move_direction.y = movementDirectionY;
        #endregion

        character_controller.Move(move_direction * Time.deltaTime);

        if (controller != null)
        {
            bool grounded = character_controller.isGrounded;
            controller.SetBool("isGrounded", grounded);

            if (!grounded)
            {
                controller.SetBool("IsRunning", false);
                controller.SetBool("IsWalking", false);
            }
        }

        #region Handles Rotation
        if (can_move)
        {
            if (is_first_person)
            {
                rotation_x += -Input.GetAxis("Mouse Y") * look_speed;
                rotation_x = Mathf.Clamp(rotation_x, -look_x_limit, look_x_limit);
                if (player_camera != null)
                {
                    player_camera.transform.localRotation = Quaternion.Euler(rotation_x, 0, 0);
                }
                transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * look_speed, 0);
            }
            else
            {
                tp_yaw += Input.GetAxis("Mouse X") * look_speed;
                tp_pitch -= Input.GetAxis("Mouse Y") * look_speed;
                tp_pitch = Mathf.Clamp(tp_pitch, third_person_min_pitch, third_person_max_pitch);
            }
        }
        else
        {
            move_direction = Vector3.zero;
        }
        #endregion
    }

    void LateUpdate()
    {
        if (!is_first_person && third_person_camera != null)
        {
            Quaternion rotation = Quaternion.Euler(tp_pitch, tp_yaw, 0f);
            Vector3 pivotPosition = transform.position + third_person_offset;
            Vector3 direction = -(rotation * Vector3.forward);
            float targetDistance = third_person_distance;

            if (Physics.SphereCast(
                pivotPosition,
                camera_collision_radius,
                direction,
                out RaycastHit hit,
                third_person_distance,
                camera_collision_layers,
                QueryTriggerInteraction.Ignore))
            {
                targetDistance = Mathf.Clamp(hit.distance - camera_collision_radius, min_camera_distance, third_person_distance);
            }
            if (targetDistance < current_tp_distance)
            {
                current_tp_distance = targetDistance;
            }
            else
            {
                current_tp_distance = Mathf.Lerp(current_tp_distance, targetDistance, camera_collision_smooth * Time.deltaTime);
            }

            third_person_camera.transform.position = pivotPosition + (direction * current_tp_distance);
            third_person_camera.transform.LookAt(pivotPosition);
        }
    }

    private void SetCameraMode(bool useFirstPerson)
    {
        if (player_camera != null)
        {
            player_camera.enabled = useFirstPerson;
            AudioListener fpListener = player_camera.GetComponent<AudioListener>();
            if (fpListener != null) fpListener.enabled = useFirstPerson;
        }

        if (third_person_camera != null)
        {
            third_person_camera.enabled = !useFirstPerson;
            AudioListener tpListener = third_person_camera.GetComponent<AudioListener>();
            if (tpListener != null) tpListener.enabled = !useFirstPerson;
        }

        if (useFirstPerson)
        {
            transform.rotation = Quaternion.Euler(0f, tp_yaw, 0f);
            rotation_x = 0f;
            if (player_camera != null) player_camera.transform.localRotation = Quaternion.identity;
        }
        else
        {
            tp_yaw = transform.eulerAngles.y;
            tp_pitch = 15f;
            current_tp_distance = third_person_distance;
        }
    }
}