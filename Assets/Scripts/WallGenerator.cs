using System;
using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator
{
    public static void CreateWallsFromFloorPositions(TilemapVisualizer tilemapVisualizer, HashSet<Vector2Int> floorPositions)
    {
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2D.cardinalDirectionsList);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2D.diagonalDirectionsList);

        CreateBasicWall(tilemapVisualizer, basicWallPositions, floorPositions);
        CreateCornerWall(tilemapVisualizer, cornerWallPositions, floorPositions);
    }

    private static void CreateCornerWall(TilemapVisualizer tilemapVisualizer, HashSet<Vector2Int> cornerWallPositions, 
        HashSet<Vector2Int> floorPositions)
    {
        foreach (var pos in cornerWallPositions)
        {
            string neighborsBinaryType = BuildNeighborBinaryType(Direction2D.eightDirectionsList, floorPositions, pos);
            tilemapVisualizer.PaintCornerTile(pos, neighborsBinaryType);
        }
    }

    private static void CreateBasicWall(TilemapVisualizer tilemapVisualizer, HashSet<Vector2Int> basicWallPositions, 
        HashSet<Vector2Int> floorPositions)
    {
        foreach (var pos in basicWallPositions)
        {
            string neighborsBinaryType = BuildNeighborBinaryType(Direction2D.cardinalDirectionsList, floorPositions, pos);
            tilemapVisualizer.PaintWallTile(pos, neighborsBinaryType);
        }
    }

    private static string BuildNeighborBinaryType(List<Vector2Int> directionList, HashSet<Vector2Int> floorPositions, Vector2Int position)
    {
        string neighborsBinaryType = string.Empty;

        foreach (var direction in directionList)
        {
            var neighborPosition = position + direction;

            neighborsBinaryType += (floorPositions.Contains(neighborPosition)) ? "1" : "0";
        }

        return neighborsBinaryType;
    }

    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionsList)
    {
        HashSet<Vector2Int> wallPos = new HashSet<Vector2Int>();
        foreach (var pos in floorPositions)
        {
            foreach (var dir in directionsList)
            {
                var neighborPos = pos + dir;
                if (!floorPositions.Contains(neighborPos))
                    wallPos.Add(neighborPos);
            }
        }
        return wallPos;
    }
}
