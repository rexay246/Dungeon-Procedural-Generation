using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class PropPlacementManager : MonoBehaviour
{
    [SerializeField]
    DungeonData dungeonData;

    [SerializeField]
    private List<Prop> propsToPlace;

    [SerializeField]
    private int maxPropsPerRoom = 5;

    [SerializeField]
    private GameObject propPrefab;

    public UnityEvent OnFinished;

    public void ProcessRooms()
    {
        if (dungeonData == null)
            return;

        foreach (Room room in dungeonData.Rooms)
        {
            PlacePropsInRoom(room, maxPropsPerRoom);
        }

        OnFinished?.Invoke();
    }

    private void PlacePropsInRoom(Room room, int budget)
    {
        if (budget <= 0)
            return;

        int placed = 0;

        foreach (var prop in propsToPlace.OrderBy(_ => Guid.NewGuid()))
        {
            if (placed >= budget) break;

            var zones = BuildZones(prop, room).OrderBy(_ => Guid.NewGuid()).ToList();
            int targetCount = UnityEngine.Random.Range(prop.PlacementQuantityMin, 
                prop.PlacementQuantityMax + 1);

            for (int i = 0; i < targetCount; i++)
            {
                foreach (var (tiles, placement) in zones)
                {
                    if (placed >= budget) break;

                    var available = new HashSet<Vector2Int>(tiles);
                    available.ExceptWith(dungeonData.Path);
                    available.ExceptWith(room.PropPositions);

                    var placedAt = TryPlaceProp(room, prop, available.OrderBy(_ => 
                        Guid.NewGuid()).ToList(), placement);
                    if (placedAt.HasValue)
                    {
                        placed++;
                        if (prop.PlaceAsGroup)
                            PlaceGroupProps(room, placedAt.Value, prop);
                    }
                }
            }
        }
    }

    private List<(HashSet<Vector2Int>, PlacementOriginCorner)> BuildZones(Prop prop, Room room)
    {
        var zones = new List<(HashSet<Vector2Int>, PlacementOriginCorner)>();

        if (prop.Corner) 
            zones.Add((room.CornerTiles, PlacementOriginCorner.BottomLeft));
        if (prop.NearWallLeft) 
            zones.Add((room.NearWallTilesLeft, PlacementOriginCorner.BottomLeft));
        if (prop.NearWallRight) 
            zones.Add((room.NearWallTilesRight, PlacementOriginCorner.TopRight));
        if (prop.NearWallUP) 
            zones.Add((room.NearWallTilesUp, PlacementOriginCorner.TopLeft));
        if (prop.NearWallDown) 
            zones.Add((room.NearWallTilesDown, PlacementOriginCorner.BottomLeft));
        if (prop.Inner) 
            zones.Add((room.InnerTiles, PlacementOriginCorner.BottomLeft));

        return zones;
    }

    private Vector2Int? TryPlaceProp(Room room, Prop prop, List<Vector2Int> available, 
        PlacementOriginCorner placement)
    {
        foreach (var pos in available)
        {
            if (room.PropPositions.Contains(pos)) continue;

            var footprint = GetPropFootprint(prop, available, pos, placement);
            if (footprint.Count != prop.PropSize.x * prop.PropSize.y) continue;

            SpawnPropAt(room, pos, prop);
            foreach (var tile in footprint)
                room.PropPositions.Add(tile);

            return pos;
        }

        return null;
    }

    private List<Vector2Int> GetPropFootprint(Prop prop, List<Vector2Int> available, 
        Vector2Int origin, PlacementOriginCorner placement)
    {
        var footprint = new List<Vector2Int>();

        int xStart = placement is PlacementOriginCorner.BottomRight or PlacementOriginCorner.TopRight
            ? -prop.PropSize.x + 1 : 0;
        int yStart = placement is PlacementOriginCorner.TopLeft or PlacementOriginCorner.TopRight
            ? -prop.PropSize.y + 1 : 0;

        for (int x = xStart; x < xStart + prop.PropSize.x; x++)
            for (int y = yStart; y < yStart + prop.PropSize.y; y++)
            {
                var check = origin + new Vector2Int(x, y);
                if (available.Contains(check))
                    footprint.Add(check);
            }

        return footprint;
    }

    private void PlaceGroupProps(Room room, Vector2Int origin, Prop prop)
    {
        int count = Mathf.Clamp(UnityEngine.Random.Range(prop.GroupMinCount, 
            prop.GroupMaxCount) - 1, 0, 8);

        var nearby = new List<Vector2Int>();
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                var pos = origin + new Vector2Int(x, y);
                if (room.FloorTiles.Contains(pos) &&
                    !dungeonData.Path.Contains(pos) &&
                    !room.PropPositions.Contains(pos))
                    nearby.Add(pos);
            }

        nearby = nearby.OrderBy(_ => Guid.NewGuid()).ToList();

        for (int i = 0; i < Mathf.Min(count, nearby.Count); i++)
            SpawnPropAt(room, nearby[i], prop);
    }

    private void SpawnPropAt(Room room, Vector2Int position, Prop prop)
    {
        var go = Instantiate(propPrefab);
        var sr = go.GetComponentInChildren<SpriteRenderer>();
        sr.sprite = prop.PropSprite;

        var col = sr.gameObject.AddComponent<CapsuleCollider2D>();
        col.offset = Vector2.zero;
        col.size = new Vector2(prop.PropSize.x * 0.8f, prop.PropSize.y * 0.8f);
        if (prop.PropSize.x > prop.PropSize.y)
            col.direction = CapsuleDirection2D.Horizontal;

        go.transform.localPosition = (Vector2)position;
        sr.transform.localPosition = (Vector2)prop.PropSize * 0.5f;

        room.PropPositions.Add(position);
        room.PropObjectReferences.Add(go);
    }
}

public enum PlacementOriginCorner
{
    BottomLeft,
    BottomRight,
    TopLeft,
    TopRight
}
