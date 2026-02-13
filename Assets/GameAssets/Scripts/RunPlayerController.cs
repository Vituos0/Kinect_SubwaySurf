using UnityEngine;
using System.Collections;

public class RunPlayerController : MonoBehaviour
{

    [Header("Movement Settings")]
    public float moveForwardSpeed = 8f;
    public float laneDistance = 2f;
    public float jumpForce = 6f;
    public float horizontalSpeed = 10f;
    public float gravity = -22f;
    public float slideDuration = .68f;


    [Header("Components")]
    public CharacterController char_controller;
    public Animator animator;

    //========== Private Variables ==========
    private int desiredLane = 1; // 0: Left, 1: Middle, 2: Right
    private float verticalVelocity;
    private bool isSliding = false;

    private void Update()
    {
        PlayerMove();
        TestControls();
    }

    //==========MOVEMENT LOGIC=========
    public void PlayerMove()
    {
        // ---------Horizontal Movement---------
        Vector3 move = Vector3.forward * moveForwardSpeed;
        float targetX = (desiredLane - 1) * laneDistance;   

        float newX = Mathf.Lerp(transform.position.x, targetX, horizontalSpeed * Time.deltaTime);
        move.x = (newX - transform.position.x)/Time.deltaTime;


        // ---------Vertical Movement---------
        if(char_controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -1f; // Small negative value to keep the player grounded
           // animator.SetBool("isGrounded", true);
            animator.SetBool("IsJumping", false);
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
            //animator.SetBool("isGrounded", false);
        }
        
        move.y = verticalVelocity;
        char_controller.Move(move * Time.deltaTime); 
        if(char_controller.isGrounded )
        {
            animator.SetBool("IsJumping",false);
        }    
    }
    
    public void SetLane(int lane)
    {
        desiredLane = lane;
    }

    public void TestControls()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            desiredLane = Mathf.Min(desiredLane + 1, 2);
        }

        if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            desiredLane = Mathf.Max(desiredLane - 1, 0);
        }
        if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }
        if(Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Slide();
        }
#endif
    }


    public void Jump()
    {
       // if (!char_controller.isGrounded) return;
        verticalVelocity = jumpForce;
        animator.SetBool("IsJumping", true);
    }

    public void Slide()
    {
        if (!isSliding && char_controller.isGrounded) 
        StartCoroutine(DoSlide());
    }

    private IEnumerator DoSlide()
    {
        isSliding = true;
        animator.SetBool("IsSliding", true);
        float originalHeight = char_controller.height;
        Vector3 originalCenter = char_controller.center;

        char_controller.height /= 2f;
        char_controller.center -= new Vector3(originalCenter.x, originalCenter.y /2, originalCenter.z);
        
        yield return new WaitForSeconds(slideDuration);
        char_controller.height = originalHeight;
        char_controller.center = originalCenter;

        animator.SetBool("IsSliding", false);
        isSliding = false;
    }

}
