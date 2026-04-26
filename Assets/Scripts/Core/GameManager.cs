using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public MapGenerator mapGenerator;
	public MapRenderer mapRenderer;

	public GameObject playerPrefab;
	public GameObject enemyPrefab;
	public GameObject floorPrefab;
	public GameObject wallPrefab;

	public Transform mapRoot;
	public Transform actorRoot;

	public PlayerController player;
	//public EnemyController enemy;
	//public List<EnemyController> enemies;

	public MapData map;
	public TurnManager turnManager = new TurnManager();

	public FOVSystem fovSystem = new FOVSystem();
	//public FOVSystem fovSystem;


	void Start()
	{
		// ① マップ生成
		int seed = System.Environment.TickCount;
		//map = mapGenerator.Generate(seed);	// ランダムマップ生成
		map = mapGenerator.Generate(12345);		// 固定マップ生成

		mapRenderer.Init(map);

		// ② マップ描画
		GenerateMapVisual();

		// ③ プレイヤー生成
		Vector2Int startPos =
			mapGenerator.rooms[0].Center();

		//GameObject pObj = Instantiate(playerPrefab, new Vector3(25, 0, 25), Quaternion.identity, actorRoot);
		GameObject pObj =
			Instantiate(
				playerPrefab,
				GridToWorld(startPos),
				Quaternion.identity,
				actorRoot
			);
		player = pObj.GetComponent<PlayerController>();

		Debug.Log(startPos);

		player.Init(startPos, map, this);
		//player.Init(new Vector2Int(25, 25), map, this);

		fovSystem.Init(map, player);
		fovSystem.ComputeFOV();
		mapRenderer.UpdateVisual();

		// ④ 敵生成
		//GameObject eObj = Instantiate(enemyPrefab, new Vector3(30, 0, 30), Quaternion.identity, actorRoot);
		//enemy = eObj.GetComponent<EnemyController>();
		//enemy.Init(new Vector2Int(30, 30), map, player, this);
		for (int i = 1; i < mapGenerator.rooms.Count; i++)
		{
			Vector2Int pos =
				mapGenerator.rooms[i].Center();

			//turnManager.enemies.Clear();
			SpawnEnemy(pos);
		}

		// ⑤ ターン管理
		turnManager.Init(player);
	}

	void GenerateMapVisual()
	{
		for (int x = 0; x < 64; x++)
			for (int y = 0; y < 64; y++)
			{
				GameObject prefab = map.tiles[x, y] == TileType.Wall
					? wallPrefab
					: floorPrefab;

				Instantiate(prefab, new Vector3(x, Height.Floor, y), Quaternion.identity, mapRoot);
			}
	}

	public void UpdateFOV()
	{
		fovSystem.ComputeFOV();
		mapRenderer.UpdateVisual();
	}

	public void EnemyTurn()
	{
		turnManager.EnemyTurn();
	}
	void SpawnEnemy(Vector2Int pos)
	{
		GameObject eObj =
			Instantiate(enemyPrefab,
			new Vector3(pos.x, Height.Actor, pos.y),
			Quaternion.identity,
			actorRoot);

		EnemyController enemy =
			eObj.GetComponent<EnemyController>();

		enemy.Init(pos, map, player, this);

		turnManager.AddEnemy(enemy);

	}

	Vector3 GridToWorld(Vector2Int p)
	{
		return new Vector3(p.x, 0, p.y);
	}
}