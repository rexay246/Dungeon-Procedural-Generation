using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class WallGenerator
{
    public static void CreateWallsFromFloorPositions(TilemapVisualizer tilemapVisualizer, HashSet<Vector2Int> floorPositions)
    {
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2D.cardinalDirectionsList);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2D.diagonalDirectionsList);

        foreach (var pos in basicWallPositions)
            tilemapVisualizer.PaintWallTile(pos, BuildBinaryNeighbourMask(Direction2D.cardinalDirectionsList, floorPositions, pos));

        foreach (var pos in cornerWallPositions)
            tilemapVisualizer.PaintCornerTile(pos, BuildBinaryNeighbourMask(Direction2D.eightDirectionsList, floorPositions, pos));
    }

    private static string BuildBinaryNeighbourMask(List<Vector2Int> directions, HashSet<Vector2Int> floor, Vector2Int pos)
    {
        return string.Concat(directions.Select(dir => floor.Contains(pos + dir) ? "1" : "0"));
    }

    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionsList)
    {
        return floorPositions
            .SelectMany(pos => directionsList
                .Select(dir => pos + dir)
                .Where(neighbour => !floorPositions.Contains(neighbour)))
            .ToHashSet();
    }
}
