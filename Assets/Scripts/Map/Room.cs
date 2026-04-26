using UnityEngine;

public class Room
{
	public int x;
	public int y;
	public int width;
	public int height;

	public Room(int x, int y, int w, int h)
	{
		this.x = x;
		this.y = y;
		width = w;
		height = h;
	}

	public Vector2Int Center()
	{
		return new Vector2Int(
			x + width / 2,
			y + height / 2
		);
	}

	public bool Intersects(Room other)
	{
		return !(x + width < other.x ||
				 other.x + other.width < x ||
				 y + height < other.y ||
				 other.y + other.height < y);
	}
}