using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text[] p1Ui;

    [SerializeField] private TMP_Text[] p2Ui;
    [SerializeField] private GameObject p2Stats;

    private Dictionary<int, TMP_Text[]> uiByIndex;

    private Action<Player, PowerUp> powerUpHandler;
    private Action playerJoinedHandler;

    private bool logUpdate = false;

    private void Awake()
    {
        uiByIndex = new()
        {
            { 0, p1Ui },
            { 1, p2Ui },
        };

        powerUpHandler = (_, _) => UpdateAllUi();
        playerJoinedHandler = () => UpdateAllUi();

        Debug.Log("awake S");
    }

    private void OnEnable()
    {
        EventManager.OnPickPowerUp += powerUpHandler;
        EventManager.OnNewPlayerJoined += playerJoinedHandler;

        Debug.Log("enable S");
    }

    private void OnDisable()
    {
        EventManager.OnPickPowerUp -= powerUpHandler;
        EventManager.OnNewPlayerJoined -= playerJoinedHandler;

        Debug.Log("disable S");
    }

    private void Start()
    {
        UpdateAllUi();
        Debug.Log("start S");
    }

    private void Update()
    {
        if (!logUpdate)
        {
            Debug.Log("update S");
            logUpdate = true;
        }
    }

    private void OnDestroy()
    {
        Debug.Log("destroy S");
    }





    public void UpdateAllUi()
    {
        var players = GameManager.Instance.currentPlayers;

        p2Stats.SetActive(GameManager.Instance.IsLocalMultiplayer);

        foreach (var player in players)
        {
            var pIndex = player.PlayerIndex;
            if (uiByIndex.ContainsKey(pIndex))
            {
                UpdateStatsUi(player.GetComponent<Stats>(), uiByIndex[pIndex]);
            }
        }
    }

    private void UpdateStatsUi(Stats stats, TMP_Text[] ui)
    {
        UpdateStatsUiText(stats.BombNum + 1, ui[0]);
        UpdateStatsUiText(stats.BombRadius + 1, ui[1]);
        UpdateStatsUiText(stats.Speed + 1, ui[2]);
        UpdateStatsUiText(stats.DashSpeed + 1, ui[3]);
    }

    private void UpdateStatsUiText(int level, TMP_Text textComp)
    {
        //textComp.text = level.ToString();
        textComp.text = new string('I', level);
    }
}
