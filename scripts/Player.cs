using Godot;

public partial class Player : Area2D, IEntity
{
    [Export]
    public PackedScene BulletScene { get; set; }
    [Export]
    public float AttackSpeed
    {
        get => _attackSpeed;
        set
        {
            _attackSpeed = value;
            if (_fireTimer != null)
                _fireTimer.WaitTime = 1f / _attackSpeed;
        }
    }
    [Export]
    public int Damage { get; set; } = 10;
    [Export]
    public int Health { get; set; } = 100;
    [Export]
    public int Speed { get; set; } = 400;

    private ColorRect _playerShape;
    private Vector2 _screenSize;
    private Timer _fireTimer;
    private bool _canShoot = true;
    private float _attackSpeed = 1f;

    public override void _Ready()
    {
        _screenSize = GetViewportRect().Size;
        _playerShape = GetNode<ColorRect>("ColorRect");
        InitializeFireTimer();
    }

    public override void _Process(double delta)
    {
        HandleInput(delta);
    }

    public void TakeDamage(int damage)
    {
        GD.Print($"Player: {Health} - {damage}");
        Health -= damage;
    }

    private void InitializeFireTimer()
    {
        _fireTimer = GetNode<Timer>("FireTimer");
        _fireTimer.WaitTime = 1f / AttackSpeed;
        _fireTimer.Timeout += () => _canShoot = true;
    }

    private void HandleInput(double delta)
    {
        var velocity = Vector2.Zero;

        // Maybe a switch case?
        if (Input.IsActionPressed("move_left"))
        {
            velocity.X -= Speed;
        }

        if (Input.IsActionPressed("move_right"))
        {
            velocity.X += Speed;
        }

        if (Input.IsActionPressed("move_up"))
        {
            velocity.Y -= Speed;
        }

        if (Input.IsActionPressed("move_down"))
        {
            velocity.Y += Speed;
        }

        if (Input.IsActionPressed("fire_bullet") && _canShoot)
        {
            Shoot();
            _canShoot = false;
            _fireTimer.Start();
        }

        if (velocity.Length() > 0)
        {
            velocity = velocity.Normalized() * Speed;
        }

        Position += velocity * (float)delta;
        Position = new Vector2(
          x: Mathf.Clamp(Position.X, 0, _screenSize.X),
          y: Mathf.Clamp(Position.Y, 0, _screenSize.Y));
    }

    private void Shoot()
    {
        var bullet = BulletScene.Instantiate<Bullet>();
        var temporaryMuzzlePosition = new Vector2(x: Position.X, y: Position.Y - 50);
        bullet.GlobalPosition = temporaryMuzzlePosition;

        bullet.SetCollisionLayerValue(3, true);
        bullet.SetCollisionMaskValue(2, true);

        bullet.Damage = Damage;

        GetTree().CurrentScene.AddChild(bullet);
    }

    private void OnBodyHit(Node2D body)
    {
        if (body is Enemy)
        {
            var enemy = body as Enemy;
            Health -= enemy.Damage;

            if (Health <= 0)
            {
                GD.Print("TODO");
            }

            _playerShape.Color = Colors.Red;
        }
    }

    private void OnBodyExited(Node2D body)
    {
        _playerShape.Color = Colors.White;
    }
}
