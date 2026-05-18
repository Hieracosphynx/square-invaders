using Godot;

public partial class Bullet : Area2D
{
	[Export]
	public float Speed { get; set; }

	public int Damage { get; set; }

	public override void _PhysicsProcess(double delta)
	{
		Position += -Transform.Y * Speed * (float)delta;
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
