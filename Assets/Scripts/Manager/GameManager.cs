using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UnityEvent onGameOver;

    public List<Player> players;
    public static GameManager Instance;



    [SerializeField] private PlayerInputManager playerInputManager;

    [SerializeField] private int life = 3;

    public int Life => playerInputManager.enabled ? life : 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    public void OnPlayerJoined()
    {
        EventManager.RaiseNewPlayerJoined();
        UpdatePlayerList();

        life--;

        if (life <= 0)
        {
            playerInputManager.DisableJoining();
        }
    }

    private void Start()
    {
        OnStartGame();
        if (playerInputManager.enabled) playerInputManager.EnableJoining();
    }

    private void OnStartGame()
    {
        EventManager.RaiseGameplayStart();
        UpdatePlayerList();
    }

    private void UpdatePlayerList()
    {
        players = GameObject.FindGameObjectsWithTag("Player")
            .Where(e => e.GetComponent<Health>().IsAlive)
            .Select(e => e.GetComponent<Player>()).ToList();
    }

    private void OnEnable()
    {
        EventManager.OnCharDie += HandlePlayerDie;
        //SceneManager.sceneLoaded += OnSceneLoaded;

    }

    private void OnDisable()
    {
        EventManager.OnCharDie -= HandlePlayerDie;
        //SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    //private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    if (scene.name == "Gameplay")
    //    {
    //        Debug.Log("start game");
    //        OnStartGame();
    //    }
    //}

    private void HandlePlayerDie(Health healthComp)
    {
        if (healthComp.CompareTag("Player"))
        {
            var players = GameObject.FindGameObjectsWithTag("Player");
            var alivePlayers = players.Count(e => e.GetComponent<Health>().IsAlive);

            UpdatePlayerList();

            if (alivePlayers <= 0 && Life <= 0)
            {
                onGameOver?.Invoke();
            }
        }
    }
}
