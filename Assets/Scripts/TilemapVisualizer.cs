using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapVisualizer : MonoBehaviour
{
    [SerializeField]
    private Tilemap floorTilemap, wallTilemap;
    [SerializeField]
    private TileBase floorTile;
    [SerializeField]
    private TileBase wallTop, wallSideRight, wallSideLeft, wallBottom, wallFull,
        wallInnerCornerDownLeft, wallInnerCornerDownRight,
        wallDiagonalCornerDownRight, wallDiagonalCornerDownLeft, 
        wallDiagonalCornerUpRight, wallDiagonalCornerUpLeft;

    public void PaintFloorTiles(IEnumerable<Vector2Int> positions) =>
        PaintTiles(positions, floorTilemap, floorTile);

    private void PaintTiles(IEnumerable<Vector2Int> positions, Tilemap tilemap, TileBase tile)
    {
        foreach (var position in positions)
        {
            tilemap.SetTile(tilemap.WorldToCell((Vector3Int)position), tile);
        }
    }

    public void Clear()
    {
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
    }

    internal void PaintWallTile(Vector2Int pos, string binaryType)
    {
        int typeAsInt = Convert.ToInt32(binaryType, 2);

        TileBase tile = null;
        if (WallByteTypes.wallTop.Contains(typeAsInt))
            tile = wallTop;
        else if (WallByteTypes.wallSideRight.Contains(typeAsInt))
            tile = wallSideRight;
        else if(WallByteTypes.wallSideLeft.Contains(typeAsInt))
            tile = wallSideLeft;
        else if(WallByteTypes.wallBottom.Contains(typeAsInt))
            tile = wallBottom;
        else if (WallByteTypes.wallFull.Contains(typeAsInt))
            tile = wallFull;

        if (tile != null)
            wallTilemap.SetTile(wallTilemap.WorldToCell((Vector3Int)pos), tile);
    }

    internal void PaintCornerTile(Vector2Int pos, string binaryType)
    {
        int typeAsInt = Convert.ToInt32(binaryType, 2);

        TileBase tile = null;
        if (WallByteTypes.wallInnerCornerDownLeft.Contains(typeAsInt))
            tile = wallInnerCornerDownLeft;
        else if (WallByteTypes.wallInnerCornerDownRight.Contains(typeAsInt))
            tile = wallInnerCornerDownRight;
        else if (WallByteTypes.wallDiagonalCornerDownLeft.Contains(typeAsInt))
            tile = wallDiagonalCornerDownLeft;
        else if (WallByteTypes.wallDiagonalCornerDownRight.Contains(typeAsInt))
            tile = wallDiagonalCornerDownRight;
        else if (WallByteTypes.wallDiagonalCornerUpLeft.Contains(typeAsInt))
            tile = wallDiagonalCornerUpLeft;
        else if (WallByteTypes.wallDiagonalCornerUpRight.Contains(typeAsInt))
            tile = wallDiagonalCornerUpRight;
        else if (WallByteTypes.wallFullEightDirections.Contains(typeAsInt))
            tile = wallFull;
        else if (WallByteTypes.wallBottmEightDirections.Contains(typeAsInt))
            tile = wallBottom;

        if (tile != null)
            wallTilemap.SetTile(wallTilemap.WorldToCell((Vector3Int)pos), tile);
    }
}
