using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Cinemachine;

public class AgentPlacer : MonoBehaviour
{
    [SerializeField]
    private GameObject enemyPrefab, playerPrefab;
    [SerializeField]
    private CinemachineCamera vCamera;
    [SerializeField]
    private int playerRoomIndex;

    [Header("Enemy Spawn Settings")]
    [SerializeField]
    private int minEnemiesPerRoom = 1;
    [SerializeField]
    private int maxEnemiesPerRoom = 4;
    [SerializeField]
    private bool spawnEnemiesInPlayerRoom = false;

    [SerializeField]
    DungeonData dungeonData;

    public void PlaceAgents()
    {
        if (dungeonData == null)
            return;
        for (int i = 0; i < dungeonData.Rooms.Count; i++)
        {
            var room = dungeonData.Rooms[i];
            bool isPlayerRoom = i == playerRoomIndex;

            room.PositionsAccessibleFromPath = GetAccessiblePositions(room);

            if (isPlayerRoom)
                SpawnPlayer(room);

            if (isPlayerRoom && !spawnEnemiesInPlayerRoom)
                continue;

            PlaceEnemies(room, UnityEngine.Random.Range(minEnemiesPerRoom, maxEnemiesPerRoom + 1));
        }
    }

    private void SpawnPlayer(Room room)
    {
        var player = Instantiate(playerPrefab);
        player.transform.localPosition = room.RoomCenterPos + Vector2.one * 0.5f;
        vCamera.Follow = vCamera.LookAt = player.transform;
        dungeonData.PlayerReference = player;
    }

    private List<Vector2Int> GetAccessiblePositions(Room room)
    {
        var roomFloor = new HashSet<Vector2Int>(room.FloorTiles);
        roomFloor.IntersectWith(dungeonData.Path);

        Vector2Int bfsStart;
        if (roomFloor.Count > 0)
        {
            bfsStart = roomFloor.First();
        }
        else
        {
            var center = Vector2Int.RoundToInt(room.RoomCenterPos);
            bfsStart = room.FloorTiles.Contains(center) ? center : room.FloorTiles.First();
        }

        var graph = new RoomGraph(room.FloorTiles);
        return graph.RunBFS(bfsStart, room.PropPositions)
                    .Keys.OrderBy(_ => Guid.NewGuid())
                    .ToList();
    }

    private void PlaceEnemies(Room room, int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (i >= room.PositionsAccessibleFromPath.Count) return;

            var enemy = Instantiate(enemyPrefab);
            enemy.transform.localPosition = (Vector2)room.PositionsAccessibleFromPath[i] + 
                Vector2.one * 0.5f;
            room.EnemiesInTheRoom.Add(enemy);
        }
    }
}

public class RoomGraph
{
    private static readonly List<Vector2Int> Directions = new()
    {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
    };

    private readonly Dictionary<Vector2Int, List<Vector2Int>> graph = new();

    public RoomGraph(HashSet<Vector2Int> roomFloor)
    {
        foreach (var pos in roomFloor)
        {
            graph[pos] = Directions
                .Select(d => pos + d)
                .Where(roomFloor.Contains)
                .ToList();
        }
    }

    public Dictionary<Vector2Int, Vector2Int> RunBFS(Vector2Int start, 
        HashSet<Vector2Int> blocked)
    {
        var queue = new Queue<Vector2Int>();
        var visited = new HashSet<Vector2Int> { start };
        var map = new Dictionary<Vector2Int, Vector2Int> { [start] = start };
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            foreach (var neighbour in graph[node])
            {
                if (visited.Contains(neighbour) || blocked.Contains(neighbour)) continue;
                queue.Enqueue(neighbour);
                visited.Add(neighbour);
                map[neighbour] = node;
            }
        }

        return map;
    }
}
