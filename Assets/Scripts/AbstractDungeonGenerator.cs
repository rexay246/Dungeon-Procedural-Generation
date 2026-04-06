using UnityEngine;

public abstract class AbstractDungeonGenerator : MonoBehaviour
{
    [SerializeField]
    protected TilemapVisualizer tilemapVisualizer = null;
    [SerializeField]
    protected Vector2Int startPosition = Vector2Int.zero;
    [SerializeField]
    private GameObject player;

    public void GenerateDungeonMap()
    {
        tilemapVisualizer.Clear();
        RunProceduralGeneration();

    }

    protected abstract void RunProceduralGeneration();

    protected void movePlayer(Vector2Int pos)
    {
        player.transform.position = new Vector3(pos.x, pos.y, player.transform.position.z);
    }
}
