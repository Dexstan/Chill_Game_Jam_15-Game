using System.Collections.Generic;
using System.IO.Hashing;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WalkableTilemap : MonoBehaviour
{
    public static WalkableTilemap Instance;

    public List<Vector3Int> walkableTiles = new List<Vector3Int>();

    public Tilemap tilemap;

    BoundsInt bounds;

    void Awake()
    {
        GenerateWalkableTiles();
    }

    void GenerateWalkableTiles()
    {
        tilemap.CompressBounds();
        bounds = tilemap.cellBounds;
        Debug.Log(bounds);


        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            TileBase tile = tilemap.GetTile(pos);
            if (tilemap.GetColliderType(pos) == Tile.ColliderType.None)
            {
                //tilemap.SetTile(pos,null);
                walkableTiles.Add(pos);
            }
        }
    }

}