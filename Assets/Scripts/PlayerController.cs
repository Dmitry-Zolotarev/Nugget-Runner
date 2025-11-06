using Cinemachine;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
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
    [SerializeField] private TextMeshProUGUI bestScoreLabel;
    [SerializeField] private TextMeshProUGUI gameOver;
    [SerializeField] private GameObject exitButton, pauseButton, resumeButton, gameUI;
    [SerializeField] private AudioSource music;
    [SerializeField] private CinemachineVirtualCamera playerCam;

    private float score = 0f, bestScore = 0f;
    private bool isGrounded = false, isPaused = false;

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
        Cursor.visible = !gameUI.activeSelf || isPaused;

        if (!gameUI.activeSelf || isPaused) return;
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.2f);

        playerBody.MovePosition(playerBody.position + Vector3.forward * speed * Time.fixedDeltaTime);

        if (playerBody.linearVelocity.y < -30f) GameOver();

        speed += accelerationRate * Time.fixedDeltaTime;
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
                if (score > bestScore) bestScoreLabel.text = "Best: " + score;
                Destroy(collision.gameObject);
                break;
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
                    float direction = swipe.x > 0 ? 1 : -1;
                    Dodge(direction * shiftDistance);
                }
                else if (swipe.y > 0) Jump();
            }
        }
    }
    public void InputJump(InputAction.CallbackContext context) 
    {
        if (context.performed) Jump();
    }
    
    public void InputDodge(InputAction.CallbackContext context)
    {
        if (context.performed) Dodge(context.ReadValue<float>());
    }
    private void Jump()
    {
        if (gameUI.activeSelf && !isPaused && isGrounded)
        {
            playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    private void Dodge(float direction)
    {
        if (gameUI.activeSelf && !isPaused)
        {
            Vector3 dodgeMove = Vector3.right * direction * shiftDistance;
            playerBody.MovePosition(playerBody.position + dodgeMove);
        }
    }
    public void InputPause(InputAction.CallbackContext context) => Pause();
 
    public void Pause()
    {
        if (!gameUI.activeSelf || gameOver.text == "Game Over!") return;
        if (!isPaused)
        {
            isPaused = true;
            music.Pause();
            Time.timeScale = 0f;
            gameOver.text = "Pause";
            exitButton.SetActive(true);
            pauseButton.SetActive(false);
            resumeButton.SetActive(true);
            gameUI.GetComponent<Image>().enabled = true;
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
            gameUI.GetComponent<Image>().enabled = false;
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
        music.Pause();
        Time.timeScale = 0f;
        gameUI.GetComponent<Image>().enabled = true;
        gameOver.text = "Game Over!";
        pauseButton.SetActive(false);
        resumeButton.SetActive(false);
        exitButton.SetActive(true);
        exitButton.transform.position += Vector3.up * 50f;        
    }
    private void SaveBestScore()
    {
        string path = Path.Combine(Application.persistentDataPath, "bestScore.txt");
        File.WriteAllText(path, bestScore.ToString());
    }
}
