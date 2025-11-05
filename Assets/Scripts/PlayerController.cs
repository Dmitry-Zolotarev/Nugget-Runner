using Cinemachine;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float shiftDistance = 2f;
    [SerializeField] private float accelerationRate = 0.1f;
    [HideInInspector] public float speed = 10f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreLabel;
    [SerializeField] private TextMeshProUGUI gameOver;
    [SerializeField] private GameObject exitButton, pauseButton, resumeButton, gameUI;
    [SerializeField] private AudioSource music;
    [SerializeField] private CinemachineVirtualCamera playerCam;

    private float score = 0f, bestScore = 0f;
    private bool onTheGround = false, isPaused = false;

    private Rigidbody playerBody;

    // Touch
    private Vector2 startTouchPos;
    private const float swipeThreshold = 100f;

    private void Start()
    {
        playerBody = GetComponent<Rigidbody>();

        exitButton.SetActive(false);
        resumeButton.SetActive(false);

        // Try to load saved best score
        string path = Path.Combine(Application.persistentDataPath, "bestScore.txt");
        if (File.Exists(path))
        {
            float.TryParse(File.ReadAllText(path), out bestScore);
        }
    }

    private void Update() => HandleTouch();

    private void FixedUpdate()
    {
        SetCameraOffset();

        if (!gameUI.activeSelf || isPaused) return;

        playerBody.MovePosition(playerBody.position + Vector3.forward * speed * Time.fixedDeltaTime);

        if (playerBody.linearVelocity.y < -30f) GameOver();

        speed += accelerationRate * Time.fixedDeltaTime;
        onTheGround = Mathf.Abs(playerBody.linearVelocity.y) < 0.1f;
    }

    private void SetCameraOffset()
    {
        var transposer = playerCam.GetCinemachineComponent<CinemachineTransposer>();
        transposer.m_FollowOffset = gameUI.activeSelf ? new Vector3(0, 2, -0.8f) : new Vector3(0, 2.6f, -3);
    }

    private void OnCollisionEnter(Collision collision)
    {
        switch (collision.collider.tag)
        {
            case "Obstacle":
                GameOver();
                break;
            case "Bonus":
                score++;
                scoreLabel.text = "Score: " + score;
                Destroy(collision.gameObject);
                break;
            case "Road":
                onTheGround = true;
                break;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Road")) onTheGround = false;
    }

    // Jump from Input System
    public void Jump(InputAction.CallbackContext context)
    {
        if (gameUI.activeSelf && context.performed && !isPaused && onTheGround)
        {
            playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void HandleTouch()
    {
        if (Input.touchCount == 0 || !gameUI.activeSelf || isPaused) return;
        var touch = Touchscreen.current.primaryTouch;

        if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
        {
            startTouchPos = touch.position.ReadValue();
        }
        else if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended)
        {
            Vector2 endTouchPos = touch.position.ReadValue();
            Vector2 swipe = endTouchPos - startTouchPos;

            if (swipe.magnitude > swipeThreshold)
            {
                if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                {
                    if (swipe.x > 0)
                    {
                        transform.position += Vector3.right * shiftDistance;
                    }    
                    else  transform.position += Vector3.left * shiftDistance;
                }
                else if (swipe.y > 0 && onTheGround)
                {
                    playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                }
            }
        }
    }
    public void Dodge(InputAction.CallbackContext context)
    {
        if (gameUI.activeSelf && !isPaused && context.performed)
        {
            float direction = context.ReadValue<float>();
            Vector3 dodgeMove = Vector3.right * direction * shiftDistance;
            playerBody.MovePosition(playerBody.position + dodgeMove);
        }
    }

    public void InputPause(InputAction.CallbackContext context) => Pause();
 
    public void Pause()
    {
        if (!gameUI.activeSelf) return;

        if (!isPaused)
        {
            isPaused = true;
            music.Pause();
            Time.timeScale = 0f;
            gameOver.text = "Pause";
            exitButton.SetActive(true);
            pauseButton.SetActive(false);
            resumeButton.SetActive(true);
        }
        else
        {
            isPaused = false;
            music.Play();
            Time.timeScale = 1f;
            gameOver.text = "";
            exitButton.SetActive(false);
            pauseButton.SetActive(true);
            resumeButton.SetActive(false);
        }
    }

    private void GameOver()
    {
        if (score > bestScore)
        {
            bestScore = score;
            SaveBestScore();
        }
        isPaused = true;
        Time.timeScale = 0f;
        gameOver.text = "Game Over!";
        exitButton.SetActive(true);
        pauseButton.SetActive(false);
    }
    private void SaveBestScore()
    {
        string path = Path.Combine(Application.persistentDataPath, "bestScore.txt");
        File.WriteAllText(path, bestScore.ToString());
    }
}
