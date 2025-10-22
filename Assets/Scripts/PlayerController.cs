using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.IO;

public class PlayerController : MonoBehaviour
{
    [Header("Physics Settings")]
    
    public float speed = 10f;
    public float jumpForce = 10f;
    public float shiftForce = 35f;
    public float accelerationRate = 0.1f;

    [Header("UI")]
    public TextMeshProUGUI scoreLabel;
    public TextMeshProUGUI bestScoreLabel;
    public TextMeshProUGUI gameOver;
    public GameObject exitButton;

    private float score = 0f;
    private float bestScore = 0f;
    private bool jump = false;
    private bool onTheGround = false;
    private bool isPaused = false;

    private Vector2 startTouchPosition;
    private Rigidbody playerBody;
    private void Start()
    {
        // Двойной вызов Pause() нужен, чтобы корректно сбросить Time.timeScale
        Pause();
        Pause();
        // Загружаем лучший счёт
        try
        {
            string path = Path.Combine(Application.persistentDataPath, "bestScore.txt");
            if (File.Exists(path))
                bestScore = float.Parse(File.ReadAllText(path));
        }
        catch (Exception) { }
        playerBody = GetComponent<Rigidbody>();
        bestScoreLabel.text = "Best: " + bestScore;
        exitButton.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        switch (collision.collider.tag)
        {
            case "Obstacle":
                GameOver();
                Destroy(collision.gameObject);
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
    public void ExitToMenu()
    {
        SceneManager.LoadScene(0);
    }
    private void GameOver()
    {
        string path = Path.Combine(Application.persistentDataPath, "bestScore.txt");
        if (score > bestScore)
        {
            bestScore = score;
            File.WriteAllText(path, bestScore.ToString());
        }
        gameOver.text = "Game Over!";
        exitButton.SetActive(true);
        Time.timeScale = 0;
    }
    public void Pause()
    {
        if (isPaused)
        {
            gameOver.text = "";
            Time.timeScale = 1;
            isPaused = false;
            exitButton.SetActive(false);
        }
        else
        {
            exitButton.SetActive(true);
            isPaused = true;
            Time.timeScale = 0;
            gameOver.text = "Pause";
        }
    }

    void Update()
    {
        // Движение вперёд
        transform.position += Vector3.forward * Time.deltaTime * speed;

        // Управление с клавиатуры
        if (Input.GetKeyDown(KeyCode.Escape)) Pause();

        if (Input.GetKey(KeyCode.A))
            transform.position += Vector3.left * Time.deltaTime * shiftForce;

        if (Input.GetKey(KeyCode.D))
            transform.position += Vector3.right * Time.deltaTime * shiftForce;

        if (Input.GetKeyDown(KeyCode.Space))
            jump = true;

        // Управление с телефона (свайпы)
        if (Input.touchCount > 0)
        {
            if (isPaused) Pause();

            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                startTouchPosition = touch.position;

            else if (touch.phase == TouchPhase.Ended)
            {
                Vector2 swipe = touch.position - startTouchPosition;

                if (swipe.magnitude > shiftForce && Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                {
                    if (swipe.x > 0)
                        transform.position += Vector3.right * shiftForce * Time.deltaTime;
                    else
                        transform.position += Vector3.left * shiftForce * Time.deltaTime;
                }
                else if (swipe.magnitude > jumpForce && swipe.y > 0)
                    jump = true;
            }
        }
    }
    void Jump()
    {
        if (onTheGround)
            playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        jump = false;
    }

    void FixedUpdate()
    {
        // Дополнительная проверка, на земле ли игрок
        onTheGround = Mathf.Abs(playerBody.velocity.y) < 0.01f;
        // Ускорение игрока со временем
        speed += Time.fixedDeltaTime * accelerationRate;

        // Границы падения
        if (transform.position.y < -30) GameOver();

        //Прыжок
        if (jump) Jump();

    }
}
