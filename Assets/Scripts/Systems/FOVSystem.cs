using UnityEngine;

public class FOVSystem
{
	private MapData map;
	private PlayerController player;

	private int radius = 6;

	public void Init(MapData m, PlayerController p)
	{
		map = m;
		player = p;
	}

	public void ComputeFOV()
	{
		ClearVisibility();

		Vector2Int origin = player.gridPos;

		for (int x = -radius; x <= radius; x++)
		{
			for (int y = -radius; y <= radius; y++)
			{
				Vector2Int target = new Vector2Int(origin.x + x, origin.y + y);

				if (!map.InBounds(target))
					continue;

				// 円形チェック
				if (x * x + y * y > radius * radius)
					continue;

				// 視線チェック（壁で遮断）
				if (HasLineOfSight(origin, target))
				{
					map.visible[target.x, target.y] = true;
					map.explored[target.x, target.y] = true;
				}
			}
		}
	}

	void ClearVisibility()
	{
		for (int x = 0; x < map.width; x++)
			for (int y = 0; y < map.height; y++)
				map.visible[x, y] = false;
	}

	// ★ここが重要（Bresenham直線アルゴリズム）
	bool HasLineOfSight(Vector2Int a, Vector2Int b)
	{
		int x0 = a.x;
		int y0 = a.y;
		int x1 = b.x;
		int y1 = b.y;

		int dx = Mathf.Abs(x1 - x0);
		int dy = Mathf.Abs(y1 - y0);

		int sx = x0 < x1 ? 1 : -1;
		int sy = y0 < y1 ? 1 : -1;

		int err = dx - dy;

		while (true)
		{
			Vector2Int p = new Vector2Int(x0, y0);

			// 壁なら遮断（スタート以外）
			if (!(p == a) && map.tiles[x0, y0] == TileType.Wall)
				return false;

			if (x0 == x1 && y0 == y1)
				break;

			int e2 = err * 2;

			if (e2 > -dy)
			{
				err -= dy;
				x0 += sx;
			}

			if (e2 < dx)
			{
				err += dx;
				y0 += sy;
			}
		}

		return true;
	}
}