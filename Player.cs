using Unity.GraphToolkit.Editor;
using UnityEngine;

public class Player : MonoBehaviour
{

    //   player move thingamajigs ! ! 
    [Space(5)]
    [Header("MOVEMENT SETTINGS")]
    [Space(5)]


    // coyote timing stuffelinis ! ! 
    public float CoyoteTime = 0.1f;
    public float CoyoteTimer = 0f;


    public float MoveSmoothTime;
    public float GravityStrenght;
    public float JumpStrenght;
    public float WalkSpeed;
    public float RunSpeed;

    private CharacterController Controller;
    private Vector3 CurrentMoveVelocity;
    private Vector3 MoveDampVelocity;

    private Vector3 CurrentForceVelocity;


    //player look whatcumacallits ! !

    [Header("CAMERA SETTINGS")]
    [Space(10)]

    public Transform PlayerCamera;
    public Vector2 Sensitivities;

    private Vector2 XYRotation;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()   
    {

        //  player look ! !

        Vector2 MouseInput = new Vector2
        {
            x = Input.GetAxis("Mouse X"),
            y = Input.GetAxis("Mouse Y")
        };

        XYRotation.x -= MouseInput.y * Sensitivities.y;
        XYRotation.y += MouseInput.x * Sensitivities.x;

        XYRotation.x = Mathf.Clamp(XYRotation.x, -90, 90f);

        transform.eulerAngles = new Vector3(0f, XYRotation.y, 0f);
        PlayerCamera.localEulerAngles = new Vector3(XYRotation.x, 0f, 0f);

        //   player move ! !

        Vector3 PlayerInput = new Vector3
        {
            x = Input.GetAxisRaw("Horizontal"),
            y = 0f,
            z = Input.GetAxisRaw("Vertical")
        };

        if (PlayerInput.magnitude > 1f)
            PlayerInput.Normalize();

        Vector3 MoveVector = transform.TransformDirection(PlayerInput);
        float CurrentSpeed = Input.GetKey(KeyCode.LeftShift) ? RunSpeed : WalkSpeed;

        CurrentMoveVelocity = Vector3.SmoothDamp(
            CurrentMoveVelocity,
            MoveVector * CurrentSpeed,
            ref MoveDampVelocity,
            MoveSmoothTime
         );


        // ground checking and jumping !!

        if (Controller.isGrounded)
        {
            CurrentForceVelocity.y = -2f;
            CoyoteTimer = CoyoteTime;  // when grounded, reset timer

            if (Input.GetKey(KeyCode.Space))
                CurrentForceVelocity.y = JumpStrenght;
        }
        else
        {
            CurrentForceVelocity.y -= GravityStrenght * Time.deltaTime;
            CoyoteTimer -= Time.deltaTime;


            // if there is coyote time left, player can jump  ! ! 

            if (CoyoteTimer > 0f && Input.GetKey(KeyCode.Space))
                CurrentForceVelocity.y = JumpStrenght;
        }


        Vector3 totalMove = (CurrentForceVelocity + CurrentMoveVelocity) * Time.deltaTime;
        Controller.Move(totalMove);
    }
}
