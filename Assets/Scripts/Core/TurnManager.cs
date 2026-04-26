using System.Collections.Generic;
using UnityEngine;

public class TurnManager
{
	public PlayerController player;
	//public EnemyController enemy;
	public List<EnemyController> enemies =
		new List<EnemyController>();

	public void Init(PlayerController p)
	{
		player = p;
	}

	public void AddEnemy(EnemyController e)
	{
		if (e == null)
		{
			UnityEngine.Debug.LogError(
				"Enemy is NULL!"
			);
			return;
		}

		enemies.Add(e);
	}

	public void EnemyTurn()
	{
		//Debug.Log("Enemy count: " + enemies.Count);

		foreach (var enemy in enemies)
		{
			enemy.TakeTurn();
		}
	}
}