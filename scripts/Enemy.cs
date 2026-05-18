using Godot;

public partial class Enemy : Area2D, IEntity
{
	[Export]
	public float AttackSpeed { get; set; } = 20;

	[Export]
	public int Damage { get; set; } = 15;

	[Export]
	public int Health { get; set; } = 50;

	[Export]
	public int Speed { get; set; } = 800;

	public Vector2 Velocity { get; set; }

	public override void _Process(double delta)
	{
		Position += Velocity * (float)delta;
	}

	public void TakeDamage(int damage)
	{
		GD.Print($"Enemy: {Health} - {damage}");

		Health -= damage;

		if (Health <= 0)
		{
			QueueFree();
		}
	}

	private void OnAreaEntered(Area2D body)
	{
		if (body is Enemy || !(body is Bullet)) { return; }
	}
}
