using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
	int mapWidth = 64;
	int mapHeight = 64;

	int roomCount = 8;

	public List<Room> rooms = new List<Room>();

	public MapData Generate(int seed)
	{
		Random.InitState(seed);

		MapData map = new MapData(mapWidth, mapHeight);

		// ‘S•”•Ç
		for (int x = 0; x < mapWidth; x++)
			for (int y = 0; y < mapHeight; y++)
				map.tiles[x, y] = TileType.Wall;

		// ^‚ñ’†•”‰®
		//for (int x = 20; x < 44; x++)
		//	for (int y = 20; y < 44; y++)
		//		map.tiles[x, y] = TileType.Floor;

		//List<Room> rooms = new List<Room>();
		rooms.Clear();

		for (int i = 0; i < roomCount; i++)
		{
			CreateRoom(map, rooms);
		}

		ConnectRooms(map, rooms);

		return map;
	}
	void CreateRoom(MapData map, List<Room> rooms)
	{
		int w = Random.Range(6, 12);
		int h = Random.Range(6, 12);

		int x = Random.Range(1, map.width - w - 1);
		int y = Random.Range(1, map.height - h - 1);

		Room newRoom = new Room(x, y, w, h);

		foreach (var r in rooms)
		{
			if (newRoom.Intersects(r))
				return;
		}

		rooms.Add(newRoom);

		for (int i = x; i < x + w; i++)
			for (int j = y; j < y + h; j++)
				map.tiles[i, j] = TileType.Floor;
	}
	void ConnectRooms(MapData map, List<Room> rooms)
	{
		for (int i = 1; i < rooms.Count; i++)
		{
			Vector2Int prev = rooms[i - 1].Center();
			Vector2Int curr = rooms[i].Center();

			CreateCorridor(map, prev, curr);
		}
	}
	void CreateCorridor(MapData map, Vector2Int a, Vector2Int b)
	{
		int x = a.x;
		int y = a.y;

		while (x != b.x)
		{
			map.tiles[x, y] = TileType.Floor;
			x += b.x > x ? 1 : -1;
		}

		while (y != b.y)
		{
			map.tiles[x, y] = TileType.Floor;
			y += b.y > y ? 1 : -1;
		}
	}
}