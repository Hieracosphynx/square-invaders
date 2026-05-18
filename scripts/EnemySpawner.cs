using Godot;
using System.Linq;

public partial class EnemySpawner : Node2D
{
	[Export]
	public PackedScene EnemyScene { get; set; }
	[Export]
	public int Rows { get; set; } = 5;
	[Export]
	public int Columns { get; set; } = 5;
	[Export]
	public Vector2 Spacing { get; set; } = new Vector2(60, 50);
	[Export]
	public float Speed = 100f;
	[Export]
	public float DropAmount = 40f;

	private float _direction = 1f;

	private Vector2 _screenSize;

	private bool _hasStepped = false;

	public override void _Ready()
	{
		_screenSize = GetViewportRect().Size;
		Position = new Vector2(_screenSize.X / 2f, 300);
		SpawnGrid();
	}

	public override void _Process(double delta)
	{
		Position = new Vector2(Position.X + Speed * _direction * (float)delta, Position.Y);
		var leftEdge = 50;
		var rightEdge = _screenSize.X - 50;

		// Check if any enemy hits the edge
		foreach (var enemy in GetChildren().OfType<Enemy>())
		{
			var isWithinScreenWidth =
			  enemy.GlobalPosition.X > rightEdge ||
			  enemy.GlobalPosition.X < leftEdge;

			if (!_hasStepped && isWithinScreenWidth)
			{
				//_direction *= -1f;         // reverse direction
				//Position = new Vector2(Position.X, Position.Y + DropAmount);
				//_hasStepped = true;
				Step();
				break;
			}
		}

		if (_hasStepped && GetChildren().OfType<Enemy>()
			.All(e =>
			  e.GlobalPosition.X < rightEdge &&
			  e.GlobalPosition.X > leftEdge))
		{
			_hasStepped = false;
		}
	}

	private void Step()
	{
		_direction *= -1f;
		_hasStepped = true;

		var tween = CreateTween();
		tween.TweenProperty(
		  this,
		  "position:y",
		  Position.Y + DropAmount,
		  0.3f);

		tween.Finished += () => _hasStepped = false;
	}

	private void SpawnGrid()
	{
		for (int row = 0; row < Rows; row++)
		{
			for (int col = 0; col < Columns; col++)
			{

				GD.Print($"{row}, {col}");
				var enemy = EnemyScene.Instantiate<Enemy>();
				enemy.Position = new Vector2(col * Spacing.X, row * Spacing.Y);
				AddChild(enemy);
			}
		}
	}
}
