using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RoomDataExtractor : MonoBehaviour
{
    [SerializeField]
    private DungeonData dungeonData;

    public UnityEvent OnFinishedRoomProcessing;

    public void ProcessRooms()
    {
        if (dungeonData == null)
            return;

        foreach (Room room in dungeonData.Rooms)
        {
            foreach (Vector2Int tilePosition in room.FloorTiles)
            {
                bool missingUp = !room.FloorTiles.Contains(tilePosition + Vector2Int.up);
                bool missingDown = !room.FloorTiles.Contains(tilePosition + Vector2Int.down);
                bool missingRight = !room.FloorTiles.Contains(tilePosition + Vector2Int.right);
                bool missingLeft = !room.FloorTiles.Contains(tilePosition + Vector2Int.left);

                if (missingUp) room.NearWallTilesUp.Add(tilePosition);
                if (missingDown) room.NearWallTilesDown.Add(tilePosition);
                if (missingRight) room.NearWallTilesRight.Add(tilePosition);
                if (missingLeft) room.NearWallTilesLeft.Add(tilePosition);

                int missingCount = (missingUp ? 1 : 0) + (missingDown ? 1 : 0)
                                 + (missingRight ? 1 : 0) + (missingLeft ? 1 : 0);

                if (missingCount >= 2) room.CornerTiles.Add(tilePosition);
                if (missingCount == 0) room.InnerTiles.Add(tilePosition);
            }

            room.NearWallTilesUp.ExceptWith(room.CornerTiles);
            room.NearWallTilesDown.ExceptWith(room.CornerTiles);
            room.NearWallTilesLeft.ExceptWith(room.CornerTiles);
            room.NearWallTilesRight.ExceptWith(room.CornerTiles);
        }

        OnFinishedRoomProcessing?.Invoke();
    }
}
