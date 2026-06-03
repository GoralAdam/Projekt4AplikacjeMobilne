using UnityEngine;

public class PlayerRunner : MonoBehaviour
{
    [Header("Ustawienia ruchu")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float laneDistance = 3f;
    public float laneSwitchSpeed = 10f;

    [Header("Poziom trudności (Przyspieszanie)")]
    [Tooltip("O ile gra przyspiesza z każdą sekundą")]
    public float speedIncreaseRate = 0.05f; 
    private float speedMultiplier = 1f; 

    [Header("Komponenty")]
    public Animator animator; 

    private int currentLane = 1; 
    private bool isRunning = false;
    private float currentForwardSpeed;

    void Start()
    {
        currentForwardSpeed = walkSpeed;
    }

    void Update()
    {
        speedMultiplier += speedIncreaseRate * Time.deltaTime;

        HandleInput();
        MoveForward();
        UpdateLanePosition();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isRunning = !isRunning;
            currentForwardSpeed = isRunning ? runSpeed : walkSpeed;
            
            if (animator != null)
            {
                animator.SetBool("IsRunning", isRunning);
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            currentLane--;
            if (currentLane < 0) currentLane = 0; 
        }
        
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            currentLane++;
            if (currentLane > 2) currentLane = 2; 
        }
    }

    private void MoveForward()
    {
        float actualSpeed = currentForwardSpeed * speedMultiplier;
        transform.Translate(Vector3.forward * actualSpeed * Time.deltaTime);
    }

    private void UpdateLanePosition()
    {
        Vector3 targetPosition = transform.position;
        if (currentLane == 0) targetPosition.x = -laneDistance;
        else if (currentLane == 1) targetPosition.x = 0;
        else if (currentLane == 2) targetPosition.x = laneDistance;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(targetPosition.x, transform.position.y, transform.position.z), laneSwitchSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Resource"))
        {
            RunnerGameManager.Instance.AddScore(10); 
            Destroy(other.gameObject); 
        }
        else if (other.CompareTag("Obstacle"))
        {
            RunnerGameManager.Instance.GameOver(); 
        }
    }
}