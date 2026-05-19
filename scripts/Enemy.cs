using Godot;

public partial class Enemy : Area2D, IEntity
{
    [Export]
    public PackedScene BulletScene { get; set; }

    [Export]
    public int Damage { get; set; } = 15;

    [Export]
    public int Health { get; set; } = 50;

    [Export]
    public int Speed { get; set; } = 800;

    [Export]
    public float FireRate { get; set; } = 2f;

    public Vector2 Velocity { get; set; }

    private Timer _fireTimer;
    private bool _canShoot = true;

    public override void _Ready()
    {
        InitializeFireTimer();
    }

    public override void _Process(double delta)
    {
        Position += Velocity * (float)delta;

        if (_canShoot)
        {
            Shoot();
            _canShoot = false;
            _fireTimer.Start();
        }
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

    private void InitializeFireTimer()
    {
        _fireTimer = GetNode<Timer>("FireTimer");
        _fireTimer.WaitTime = FireRate;
        _fireTimer.Timeout += () => _canShoot = true;
    }

    private void Shoot()
    {
        var bullet = BulletScene.Instantiate<Bullet>();
        var muzzlePosition = new Vector2(x: GlobalPosition.X, y: GlobalPosition.Y + 50);
        bullet.BulletColor = Colors.DarkRed;
        bullet.GlobalPosition = muzzlePosition;
        bullet.Direction = 1f;

        bullet.SetCollisionLayerValue(3, true);
        bullet.SetCollisionMaskValue(1, true);

        bullet.Damage = Damage;

        GetTree().CurrentScene.AddChild(bullet);
    }

    private void OnAreaEntered(Area2D body)
    {
        if (body is Enemy || !(body is Bullet)) { return; }
    }
}
