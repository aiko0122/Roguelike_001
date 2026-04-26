using UnityEngine;

public class MapRenderer : MonoBehaviour
{
	public GameObject floorPrefab;
	public GameObject wallPrefab;

	public Transform mapRoot;

	private GameObject[,] tiles;
	private MapData map;

	public void Init(MapData m)
	{
		map = m;
		tiles = new GameObject[map.width, map.height];

		GenerateTiles();
	}

	void GenerateTiles()
	{
		for (int x = 0; x < map.width; x++)
			for (int y = 0; y < map.height; y++)
			{
				GameObject prefab =
					map.tiles[x, y] == TileType.Wall
					? wallPrefab
					: floorPrefab;

				GameObject obj = Instantiate(
					prefab,
					new Vector3(x, Height.Floor, y),
					Quaternion.identity,
					mapRoot
				);

				tiles[x, y] = obj;
			}
	}

	public void UpdateVisual()
	{
		for (int x = 0; x < map.width; x++)
			for (int y = 0; y < map.height; y++)
			{
				var obj = tiles[x, y];
				var renderer = obj.GetComponent<Renderer>();

				if (map.visible[x, y])
				{
					obj.SetActive(true);
					renderer.material.color = Color.white;
				}
				else if (map.explored[x, y])
				{
					obj.SetActive(true);
					renderer.material.color = Color.gray;
				}
				else
				{
					obj.SetActive(false);
				}
			}
	}
}