using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public Vector2Int gridPos;
	private MapData map;
	private GameManager gm;

	public void Init(Vector2Int pos, MapData m, GameManager gameManager)
	{
		gridPos = pos;
		map = m;
		gm = gameManager;

		UpdatePosition();
		//transform.position = new Vector3(
		//	gridPos.x,
		//	Height.Actor,
		//	gridPos.y
		//);
	}

	void Update()
	{
		HandleInput();
	}

	void HandleInput()
	{
		Vector2Int dir = Vector2Int.zero;
		if (Input.GetKeyDown(KeyCode.W))
			dir = Vector2Int.up;

		if (Input.GetKeyDown(KeyCode.S))
			dir = Vector2Int.down;

		if (Input.GetKeyDown(KeyCode.A))
			dir = Vector2Int.left;

		if (Input.GetKeyDown(KeyCode.D))
			dir = Vector2Int.right;

		if (dir != Vector2Int.zero)
		{
			TryMove(dir);
		}
	}

	void TryMove(Vector2Int dir)
	{
		Vector2Int next = gridPos + dir;

		// 範囲チェック
		if (!map.InBounds(next))
			return;

		// 壁チェック
		if (!map.IsWalkable(next))
			return;

		// 移動
		gridPos = next;
		UpdatePosition();

		// 視界更新
		//gm.UpdateFOV();
		gm.fovSystem.ComputeFOV();

		gm.EnemyTurn();
	}
	void UpdatePosition()
	{
		transform.position =
			new Vector3(
				gridPos.x,
				Height.Actor,
				gridPos.y
			);
	}

}