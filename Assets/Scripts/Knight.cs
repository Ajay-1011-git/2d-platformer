using System;
using System.Numerics;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
[RequireComponent(typeof(Rigidbody2D),typeof(TouchingDirections))]

public class Knight : MonoBehaviour
{
    public float walkSpeed=3f;
    public float walkStopRate=0.05f;
    public DetectionZone attackZone;
    Rigidbody2D rb;
    TouchingDirections touchingDirections;
    Animator animator;
    public enum WalkableDirection{Right,Left}
    private WalkableDirection _walkDirection;

    private Vector2 walkDirectionVector=Vector2.right;

    public WalkableDirection WalkDirection
    {
        get{return _walkDirection;}
        set{
            if(_walkDirection!=value){
                gameObject.transform.localScale= new Vector2(gameObject.transform.localScale.x*-1,gameObject.transform.localScale.y);
                if(value==WalkableDirection.Right)
                {
                    walkDirectionVector=Vector2.right;
                }else if(value==WalkableDirection.Left)
                {
                    walkDirectionVector=Vector2.left;
                }
            }
            _walkDirection=value;

    }}
    public bool _hasTarget=false;
    public bool HasTarget{ get{return _hasTarget;} private set
    {
        _hasTarget=value;
        animator.SetBool(AnimationStrings.hasTarget,value);
    } }
    public bool canMove
    {
        get{
            return animator.GetBool(AnimationStrings.canMove);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
        touchingDirections=GetComponent<TouchingDirections>();
        animator=GetComponent<Animator>();
    }
    void Update()
    {
        HasTarget=attackZone.detectedColliders.Count>0;
    }
    void FixedUpdate()
    {
        if(touchingDirections.IsGrounded && touchingDirections.IsOnWall)
        {
            FLipDirection();
        }
        if(canMove){
            rb.linearVelocity=new Vector2(walkSpeed*walkDirectionVector.x,rb.linearVelocityY);
        }else{
            rb.linearVelocity=new Vector2(Mathf.Lerp(rb.linearVelocityX,0,walkStopRate),rb.linearVelocityY);
        }
    }

    private void FLipDirection()
    {
        if(WalkDirection==WalkableDirection.Right)
        {
            WalkDirection=WalkableDirection.Left;
        }else if(WalkDirection==WalkableDirection.Left){
            WalkDirection=WalkableDirection.Right;
        }else{
            Debug.LogError("Current walkable direction is not set to legal values of right or left");
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    
}
