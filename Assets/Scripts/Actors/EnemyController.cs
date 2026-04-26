using UnityEngine;

public class EnemyController : MonoBehaviour
{
	public Vector2Int gridPos;

	private MapData map;
	private PlayerController player;
	private GameManager gm;

	public void Init(
		Vector2Int pos, 
		MapData m, 
		PlayerController p,
		GameManager gm)
	{
		gridPos = pos;
		map = m;
		player = p;
		this.gm = gm;

		UpdatePosition();
		//transform.position = new Vector3(
		//	gridPos.x,
		//	Height.Actor,
		//	gridPos.y
		//	);

	}

	public void TakeTurn()
	{
		Vector2Int dir = GetDirToPlayer();
		Vector2Int next = gridPos + dir;

		if (map.IsWalkable(next))
		{
			gridPos = next;
			transform.position = new Vector3(gridPos.x, Height.Actor, gridPos.y);
		}
	}

	Vector2Int GetDirToPlayer()
	{
		Vector2Int p = player.gridPos;

		return new Vector2Int(
			Mathf.Clamp(p.x - gridPos.x, -1, 1),
			Mathf.Clamp(p.y - gridPos.y, -1, 1)
		);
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