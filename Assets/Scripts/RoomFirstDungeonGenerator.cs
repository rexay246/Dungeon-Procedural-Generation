using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RoomFirstDungeonGenerator : SimpleRandomWalkDungeonGenerator
{
    [SerializeField]
    private int minRoomWidth = 4, minRoomHeight = 4;
    [SerializeField]
    private int dungeonWidth = 20, dungeonHeight = 20;
    [SerializeField]
    [Range(0, 10)]
    private int offset = 1;

    [SerializeField]
    private TMP_InputField RoomSize, DungeonSize;
    [SerializeField]
    private Toggle randomWalkRoomsToggle;

    public UnityEvent OnFinishedRoomGeneration;

    [SerializeField]
    private DungeonData dungeonData;

    private void Awake()
    {
        if (dungeonData == null)
            dungeonData = gameObject.AddComponent<DungeonData>();
    }

    protected override void RunProceduralGeneration()
    {
        if (dungeonData == null)
        {
            dungeonData = gameObject.AddComponent<DungeonData>();
        }

        if (RoomSize != null && int.TryParse(RoomSize.text, out int roomSize))
        {
            if (roomSize < 5)
            {
                roomSize = 7;
            }
            minRoomWidth = roomSize;
            minRoomHeight = roomSize;
        }
        if (DungeonSize != null && int.TryParse(DungeonSize.text, out int dungeonSize))
        {
            if (dungeonSize < 10)
            {
                roomSize = 30;
            }
            dungeonWidth = dungeonSize;
            dungeonHeight = dungeonSize;
        }
        dungeonData.Reset();
        CreateRooms();

        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
    }

    private void CreateRooms()
    {
        var bounds = new BoundsInt((Vector3Int)startPosition, 
            new Vector3Int(dungeonWidth, dungeonHeight, 0));
        var roomList = ProceduralGenerationAlgorithm.BinarySpacePartitioning(bounds, 
            minRoomWidth, minRoomHeight);

        List<HashSet<Vector2Int>> roomFloors = randomWalkRoomsToggle.isOn
            ? CreateRoomsRandomly(roomList)
            : CreateSimpleRooms(roomList);

        HashSet<Vector2Int> allFloor = new HashSet<Vector2Int>();

        for (int i = 0; i < roomFloors.Count; i++)
        {
            var center = Vector2Int.RoundToInt(roomList[i].center);
            dungeonData.Rooms.Add(new Room(center, roomFloors[i]));
            allFloor.UnionWith(roomFloors[i]);
        }

        List<Vector2Int> roomCenters = dungeonData.Rooms.Select(r => 
            Vector2Int.RoundToInt(r.RoomCenterPos)).ToList();
        HashSet<Vector2Int> corridors = ConnectRooms(roomCenters);
        dungeonData.Path = corridors;
        allFloor.UnionWith(corridors);

        tilemapVisualizer.PaintFloorTiles(allFloor);
        WallGenerator.CreateWallsFromFloorPositions(tilemapVisualizer, allFloor);

        OnFinishedRoomGeneration?.Invoke();
    }

    private List<HashSet<Vector2Int>> CreateRoomsRandomly(List<BoundsInt> roomList)
    {
        List<HashSet<Vector2Int>> floors = new List<HashSet<Vector2Int>>();
        foreach (var bounds in roomList)
        {
            Vector2Int center = Vector2Int.RoundToInt(bounds.center);
            HashSet<Vector2Int> roomFloor = RunRandomWalk(randomWalkParams, center)
                .Where(pos =>
                    pos.x >= bounds.xMin + offset && pos.x <= bounds.xMax - offset &&
                    pos.y >= bounds.yMin + offset && pos.y <= bounds.yMax - offset)
                .ToHashSet();

            floors.Add(roomFloor);
        }
        return floors;
    }

    private List<HashSet<Vector2Int>> CreateSimpleRooms(List<BoundsInt> roomList)
    {
        List<HashSet<Vector2Int>> floors = new List<HashSet<Vector2Int>>();
        foreach (var bounds in roomList)
        {
            HashSet<Vector2Int> roomFloor = new HashSet<Vector2Int>();
            for (int x = offset; x < bounds.size.x - offset; x++)
                for (int y = offset; y < bounds.size.y - offset; y++)
                    roomFloor.Add((Vector2Int)bounds.min + new Vector2Int(x, y));

            floors.Add(roomFloor);
        }
        return floors;
    }

    private HashSet<Vector2Int> ConnectRooms(List<Vector2Int> roomCenters)
    {
        HashSet<Vector2Int> corridors = new HashSet<Vector2Int>();
        var currentRoomCenter = roomCenters[UnityEngine.Random.Range(0, roomCenters.Count)];
        roomCenters.Remove(currentRoomCenter);
        while (roomCenters.Count > 0)
        {
            Vector2Int nearest = roomCenters.OrderBy(c => 
                Vector2.Distance(c, currentRoomCenter)).First();
            roomCenters.Remove(nearest);
            corridors.UnionWith(CreateCorridor(currentRoomCenter, nearest));
            currentRoomCenter = nearest;
        }
        return corridors;
    }

    private HashSet<Vector2Int> CreateCorridor(Vector2Int start, Vector2Int destination)
    {
        HashSet<Vector2Int> corridor = new HashSet<Vector2Int>();
        Vector2Int pos = start;
        corridor.Add(pos);

        while (pos.y != destination.y)
        {
            pos.y += (destination.y > pos.y) ? 1 : -1;
            corridor.Add(pos);
        }
        while (pos.x != destination.x)
        {
            pos.x += (destination.x > pos.x) ? 1 : -1;
            corridor.Add(pos);
        }

        return corridor;
    }
}