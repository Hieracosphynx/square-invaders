using Godot;

public partial class Bullet : Area2D
{
	[Export]
	public float Speed { get; set; }

	public int Damage { get; set; }

	public float Direction { get; set; }

	public Color BulletColor { get; set; } = Colors.White;

	private ColorRect _colorRect;

	public override void _Ready()
	{
		_colorRect = GetNode<ColorRect>("ColorRect");
		_colorRect.Color = BulletColor;
	}

	public override void _PhysicsProcess(double delta)
	{
		Position += (Direction * Transform.Y) * Speed * (float)delta;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player || body is Enemy)
		{
			QueueFree();
		}
	}

	private void OnScreenExited()
	{
		QueueFree();
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is not IEntity) { return; }

		var entity = area as IEntity;

		entity.TakeDamage(Damage);

		QueueFree();
	}
}
