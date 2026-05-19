using Godot;

public interface IEntity
{
    [Export]
    public int Damage { get; set; }

    [Export]
    public int Health { get; set; }

    [Export]
    public float FireRate { get; set; }

    [Export]
    public int Speed { get; set; }

    public void TakeDamage(int damage);
}
