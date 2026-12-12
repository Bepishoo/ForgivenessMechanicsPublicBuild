using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
//using UnityEditor.Experimental.GraphView;
using System.Threading.Tasks;
using UnityEngine.Audio;
using System;
using Unity.VisualScripting;

public class CharacterMovement : MonoBehaviour
{
    private Rigidbody2D m_RB;

    [SerializeField] private float m_MoveSpeed;
    [SerializeField] private float m_JumpStrength;
    [SerializeField] private float m_VarJumpHeight = 0.5f;
    [SerializeField] private Transform m_RaycastPosition;
    [SerializeField] private LayerMask m_GroundLayer;
    [SerializeField] private float m_CoyoteTimeThreshold = 0.4f;
    [SerializeField] private float m_JumpBufferThreshold = 0.4f;
    //[SerializeField] private float m_JumpCooldown = 0.7f;
    [SerializeField] private float m_JumpBufferTime = 10; // set to high number so jump buffer doesn't fire on play

    [SerializeField] private float m_TimeDifference;

    [SerializeField] private ParticleSystem m_MoveSparks;

    [SerializeField] AudioSource Move_Noise;

    [SerializeField] CameraShake cameraShake;
    public AudioClip Conctrete_Scrape { get; private set; }

    private Coroutine m_CMove;

    private float m_CoyoteTimeCounter;
    private float m_InMove;
    private PlayerControls m_ActionMap;

    private bool m_IsGrounded;
    private bool m_IsJumping = false;

    private bool m_IsMoveActive;

    public float m_CanJump = 0.5f;



    private void Awake()
    {
        m_ActionMap = new PlayerControls();

        m_RB = GetComponent<Rigidbody2D>();
    }


    public void SetInMove(float direction) // This is used to setup the movement for the player. If they move it activates the coroutine to move.
    {
        m_InMove = direction;
            
        if (m_InMove == 0f)
        {
            m_IsMoveActive = false;
            m_MoveSparks.Stop();
            Move_Noise.Stop();
        }
        else
        {
            if (m_IsMoveActive) { return; }

            m_IsMoveActive = true;

            m_CMove = StartCoroutine(C_MoveUpdate());

            if (m_IsGrounded)
            {
                Debug.Log("Started");
                m_MoveSparks.Play();
                Move_Noise.Play();

            }

        }
    }

    public void JumpPerformed() // Whenever player jumps it checks for coyote timer, if the player is grounded and if jumping has been performed then jumps if conditions are met.
    {

        if (m_IsGrounded || m_CoyoteTimeCounter > 0f && m_IsJumping == false)
        {
            m_RB.AddForce(Vector2.up * m_JumpStrength, ForceMode2D.Impulse);
            m_JumpState = JumpState.Rising;
            m_CoyoteTimeCounter = 0f;
            Debug.Log("Coyote Timed");
            m_IsJumping = true;
            m_MoveSparks.Stop();
            Move_Noise.Stop();
            StartCoroutine(cameraShake.CamShake(0.2f, 0.3f));
        }
        else
        {
            m_JumpBufferTime = Time.time;
            Debug.Log("jump buffer started");
            JumpCancelled();


        }
    }

    public void JumpCancelled() // Whenever player lets go of the jump button this activates.
    {

        m_RB.linearVelocityY = m_VarJumpHeight * m_RB.linearVelocityY;
        Debug.Log("The jump has been cancelled");

    }

    IEnumerator C_MoveUpdate() // This Coroutine is used to move the player and is called in the SetInMove function.
    {
        while (m_IsMoveActive)
        {
            yield return new WaitForFixedUpdate();
            m_RB.linearVelocityX = m_MoveSpeed * m_InMove;
        }
    }

    enum JumpState
    {
        Rising,
        Apex,
        Falling,
    };

    [SerializeField] JumpState m_JumpState = JumpState.Rising;



    public Vector2 GroundedBox;



    private void FixedUpdate()
    {

        m_IsGrounded = Physics2D.OverlapBox(m_RaycastPosition.position, GroundedBox, 0, m_GroundLayer);

        if (m_IsGrounded)
        {
            m_CoyoteTimeCounter = m_CoyoteTimeThreshold;
        }
        else
        { 
            m_CoyoteTimeCounter -= Time.deltaTime;
        }

        switch(m_JumpState) // currently does not work correctly, is recognised and sees the cases but does nothing.
        {
            case JumpState.Rising:
                if (m_RB.linearVelocityY <= 0)
                {
                    m_JumpState = JumpState.Apex;
                    m_RB.gravityScale = 2f;
                }
                break;
            case JumpState.Apex:
                if (m_RB.linearVelocityY < -2f)
                {
                    m_RB.gravityScale = 0.05f;
                    m_JumpState = JumpState.Falling;
                }
                break;

            case JumpState.Falling:
                m_RB.gravityScale = 1f;
                break;
        }

    }

    private void OnDrawGizmos()
    {
        if (m_IsGrounded)
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.yellow;
        }
        Gizmos.DrawCube(m_RaycastPosition.position, GroundedBox);
    }

    private void OnCollisionEnter2D(Collision2D collision) // When the player collides with the ground it checks to see if it can buffer a jump or if it needs to activate coyote time.
    {
        m_TimeDifference = Time.time - m_JumpBufferTime;
        Debug.Log("Time Difference: " + m_TimeDifference);


        if (m_IsGrounded)
        {
            m_IsJumping = false;
        }

        if (m_InMove != 0)
        {
            m_MoveSparks.Play();
            Move_Noise.Play();
        }

        if (m_JumpBufferTime + m_JumpBufferThreshold > Time.time)
        {
            m_RB.AddForce(Vector2.up * m_JumpStrength, ForceMode2D.Impulse);

            Debug.Log("landed and jump buffered");
            m_IsJumping = true;
        }
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        // if (m_IsJumping == false && m_IsGrounded == false)
        // {
        //     m_CoyoteTimeCounter -= Time.deltaTime; Debug.Log("CoyoteCountdownStarted");
        // }
        // else if (m_IsGrounded)
        // {
        //     m_CoyoteTimeCounter = m_CoyoteTimeThreshold; Debug.Log("CoyoteTimeReset");
        // }
    }
}

