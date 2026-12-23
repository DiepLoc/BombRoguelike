using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private UnityEvent onGameOver;
    [SerializeField] private PlayerInputManager playerInputManager;
    [SerializeField] private int lives = 3;


    public List<Player> currentPlayers;
    public int Lives => playerInputManager.enabled ? lives : 0;
    public bool IsLocalMultiplayer => playerInputManager.enabled && playerDatas.Count > 1;

    public Dictionary<int, StatsData> playerDatas = new();

    private bool logUpdate = false;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        Debug.Log("awake m");

        UpdatePlayerList();
    }

    private void Update()
    {
        if (!logUpdate)
        {
            Debug.Log("update m");
            logUpdate = true;
        }
    }



    private void OnDestroy()
    {
        Debug.Log("destroy m");
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private StatsData GetPlayerData(int index)
    {
        if (!playerDatas.ContainsKey(index))
        {
            playerDatas.Add(index, new StatsData());
        }
        return playerDatas[index];
    }

    public void OnPlayerJoined(PlayerInput playerInput)
    {

        var player = playerInput.GetComponent<Player>();
        player.Init(playerInput.playerIndex, GetPlayerData(playerInput.playerIndex));


        UpdatePlayerList();
        EventManager.RaiseNewPlayerJoined();

        lives--;

        if (lives <= 0)
        {
            playerInputManager.DisableJoining();
        }
    }

    private void Start()
    {
        Debug.Log("start m");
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
        currentPlayers = GameObject.FindGameObjectsWithTag("Player")
            .Where(e => e.GetComponent<Health>().IsAlive)
            .Select(e => e.GetComponent<Player>()).ToList();
    }

    private void OnEnable()
    {
        EventManager.OnCharDied += HandlePlayerDie;
        EventManager.OnStartDying += HandlePlayerStartDying;
        //SceneManager.sceneLoaded += OnSceneLoaded;

        Debug.Log("enable m");

    }

    private void OnDisable()
    {
        EventManager.OnCharDied -= HandlePlayerDie;
        EventManager.OnStartDying -= HandlePlayerStartDying;

        Debug.Log("disable m");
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

    private void HandlePlayerStartDying(Health healthComp)
    {
        if (healthComp.CompareTag("Player"))
        {
            var alivePlayers = GetAlivePlayerCount();
            //UpdatePlayerList();

            if (alivePlayers <= 0 && Lives <= 0)
            {
                EventManager.RaiseLastPlayerDying();
            }
        }
    }

    private int GetAlivePlayerCount()
    {
        var players = GameObject.FindGameObjectsWithTag("Player");
        var alivePlayers = players.Count(e => e.GetComponent<Health>().IsAlive);
        return alivePlayers;
    }

    private void HandlePlayerDie(Health healthComp)
    {
        if (healthComp.CompareTag("Player"))
        {
            var alivePlayers = GetAlivePlayerCount();
            UpdatePlayerList();

            if (alivePlayers <= 0 && Lives <= 0)
            {
                onGameOver?.Invoke();
            }
        }
    }
}
