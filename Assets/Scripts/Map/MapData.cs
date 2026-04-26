using UnityEngine;

public enum TileType
{
	Floor,
	Wall,
	Stairs
}

public static class Height
{
	public const float Floor = -0.5f;
	public const float Actor = 0.5f;
}

public class MapData
{
	public int width;
	public int height;

	public TileType[,] tiles;

	public bool[,] visible;
	public bool[,] explored;


	public MapData(int w, int h)
	{
		width = w;
		height = h;

		tiles = new TileType[w, h];
		visible = new bool[w, h];
		explored = new bool[w, h];
	}

	public bool InBounds(Vector2Int p)
	{
		return p.x >= 0 && p.y >= 0 && p.x < width && p.y < height;
	}

	public bool IsWalkable(Vector2Int p)
	{
		return InBounds(p) && tiles[p.x, p.y] != TileType.Wall;
	}
}