using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerCollisionHandler : MonoBehaviour
{
    
    //InputAction jumpAction;
    [SerializeField] Animator animator;
    //[SerializeField] Animator animatorJump;
    [SerializeField] float collisionCooldown = 1f;
    [SerializeField] float jumpCooldown = 1f;
    [SerializeField] float adjustChangeMoveSpeedAmount = -2f;
    const string hitString = "Hit";
    const string JumpString = "Jump";
    float coolDownTimer = 0f;
    float jumpcoolDownTimer = 0f;
    LevelGenerator levelGenerator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
        //jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        coolDownTimer += Time.deltaTime;
        jumpcoolDownTimer += Time.deltaTime;
        // if(jumpAction.IsPressed())
        // {
        //     OnJump();
        // }
    }
    private void OnCollisionEnter(Collision other)
    {
        if(coolDownTimer <  collisionCooldown) return;
        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
        animator.SetTrigger(hitString);
        Debug.Log(other.gameObject.name);
        coolDownTimer = 0f;
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        Debug.Log("Jump called");
        if(jumpcoolDownTimer <  jumpCooldown) return;
        animator.SetTrigger(JumpString);
        jumpcoolDownTimer = 0f;
    }
    
}
