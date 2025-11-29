using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static Doozy.Runtime.UIManager.Components.UIToggleGroup;

public class GameBehavior : MonoBehaviour
{
    [Header(" Ключевые объекты на сцене:")]
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject platform;
    [SerializeField] private TMP_Text pointsText;
    [Header(" Настройки:")]
    [Tooltip("Указанную сцену необходимо назначить в Build Settings")]
    [SerializeField] private string menuSceneName;
    [SerializeField] private float startBallForce;
    [Tooltip("Скорость платформы влияет только на управление через клавиатуру")]
    [SerializeField] private float platformSpeed;
    [Header(" События:")]
    [SerializeField] private UnityEvent onLose;
    [SerializeField] private UnityEvent onWin;


    private int points;
    private SceneController sceneController;
    private Rigidbody2D ballRb;
    private Vector2 touchPosition;
    private bool isGameInProcess;
    private bool isGameOver;
    private int bricksQuantity;

    private float moveDirection = 0;

    private void Start()
    {
        LoadPoints();
        platform.GetComponent<SpriteRenderer>().material = MenuActions.CurrentPlatformMaterial;
        bricksQuantity = GetComponent<MapGenerator>().MapForGeneration.BricksQuantity;
        pointsText.text = this.points.ToString();
        try
        {
            ball ??= GameObject.FindGameObjectWithTag("Ball");
            platform ??= GameObject.FindGameObjectWithTag("Platform");
            ballRb = ball.GetComponent<Rigidbody2D>();
            sceneController = GetComponent<SceneController>();
        }
        catch(Exception ex)
        {
            Debug.LogError($"Возникла ошибка при назначении компонентов GameBehavior: {ex}");
        }

        touchPosition = Camera.main.WorldToScreenPoint(platform.transform.position);
    }

    private void Update()
    {
        if (platform.transform.position.y - ball.transform.position.y > 1)
        {
            onLose.Invoke();
            isGameOver = true;
        }

        if (bricksQuantity == 0)
        {
            onWin.Invoke();
            isGameOver = true;
        }
        #region Управление для телефона
#if UNITY_ANDROID

        if (!isGameOver)
        {
            if (Input.touchCount > 0 && isGameInProcess)
                MovePlatform();

            else if (Input.touchCount > 0)
                GameStart();
        }

#endif
        #endregion

        #region Управление для редактора
#if UNITY_EDITOR
        if(isGameInProcess && !isGameOver)
            platform.transform.Translate(Vector2.right * moveDirection * platformSpeed * Time.deltaTime);
#endif
        #endregion
    }

    private void GameStart()
    {
        ballRb.AddForce(Vector2.one * startBallForce);
        isGameInProcess = true;
    }

    public void MovePlatform() =>
        platform.transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position).x,
                                                                                 platform.transform.position.y,
                                                                                 platform.transform.position.z);
    public void BrickDestroy() =>
        bricksQuantity--;

    #region Обработка ввода для редактора
#if UNITY_EDITOR

    public void OnMove(InputValue value) =>
        moveDirection = value.Get<float>();

    public void OnGameStart(InputValue value)
    {
        if(!isGameInProcess)
            GameStart();
    }

#endif
    #endregion

    #region Обработка очков
    public void AddPoints(int points)
    {
        this.points += points;
        pointsText.text = this.points.ToString();
    }

    public void LoadMainMenu()
    {
        SavePoints();
        sceneController.LoadScene(menuSceneName);
    }

    public void SavePoints()
    {
        PlayerPrefs.SetInt("Points", points);
        PlayerPrefs.Save();
    }

    private void LoadPoints() =>
        points = PlayerPrefs.GetInt("Points", 0);
    #endregion

    private void OnApplicationQuit() =>
        SavePoints();
}