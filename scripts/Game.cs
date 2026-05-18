using Godot;

public partial class Game : Node2D
{
	private EnemySpawner _enemySpawner;

	public override void _Ready()
	{
		_enemySpawner = GetNode<EnemySpawner>("EnemySpawner");
	}
}
