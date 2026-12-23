using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private List<Player> players => GameManager.Instance.currentPlayers;
    [SerializeField] private float smoothTime = 0.2f;

    [SerializeField] private float smoothLerpRate;
    private Vector3 velocity = Vector3.zero;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
    }

    private void LateUpdate()
    {
        var playerList = players;

        if (playerList.Count == 0) return;

        var playerPositions = playerList.Select(e => e.transform.position).ToArray();
        var center = Utils.FindCenter(playerPositions);

        ForcusPoint(center);
    }

    private void ForcusPoint(Vector2 point)
    {
        if (smoothLerpRate > 0)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(point.x, point.y, transform.position.z),
                smoothLerpRate * Time.deltaTime * 60
            );
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                new Vector3(point.x, point.y, transform.position.z),
                ref velocity,
                smoothTime
            );
        }
        //transform.position = new Vector3(point.x, point.y, transform.position.z);
    }


}
