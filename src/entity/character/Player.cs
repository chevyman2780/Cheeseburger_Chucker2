using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using System.Runtime.InteropServices;

namespace Cheeseburger_Chucker2.src;

internal class Player : Character
{
    public override string Tag => "player";
    protected override float _movementSpeed => 250;
    public override int MaxHealth => 100;

    private readonly Controller _controller;
    private Rectangle _window;

    private string _facing;

    private bool _firing; // is the player shooting or not shooting currently

    public Player(AssetManager assetManager, Controller controller, Rectangle window)
    {
        _controller = controller;
        _window = window;

        Health = MaxHealth;
        Width = assetManager.GetTextureWidth(Tag);
        Height = assetManager.GetTextureHeight(Tag);
    }

    public override void Update(double dt)
    {
        ProcessInput(_controller, dt);
        CheckBounds(_window);
        UpdateEffects(dt);

        if (Health < 0)
        {
            Kill();
        }
    }

    public void OnWindowResize(Rectangle window)
    {
        _window = window;
    }

    private void CheckBounds(Rectangle window)
    {
        float x = MathHelper.Clamp(Position.X, 0, window.Width - Width);
        float y = MathHelper.Clamp(Position.Y, 0, window.Height - Height);
        Position = new Vector2(x, y);
    }

    protected void ProcessInput(Controller controller, double dt)
    {
        Direction = Vector2.Zero;

        // Come up with something better later
        Vector2 temporaryDirection = Vector2.Zero;

        if (controller.ReadMoveInput(Keys.D))
        {
            temporaryDirection += new Vector2(1, 0);
            _facing = "RIGHT";
        }
        if (controller.ReadMoveInput(Keys.A))
        {
            temporaryDirection += new Vector2(-1, 0);
            _facing = "LEFT";
        }
        if (controller.ReadMoveInput(Keys.S)) {
            temporaryDirection += new Vector2(0, 1);
        }
        if (controller.ReadMoveInput(Keys.W)) {
            temporaryDirection += new Vector2(0, -1);
        }

        Direction = temporaryDirection;

        Move(Direction, dt);


        if (_facing == "LEFT")
        {
            _flippedHorizontally = true;
        }
        else if (_facing == "RIGHT")
        {
            _flippedHorizontally = false;
        }

        if (controller.ReadMoveInput(Keys.Space))
        {
            _firing = true;
        }
        else if (!controller.ReadMoveInput(Keys.Space))
        {
            _firing = false;
        }
    }

    private void Move(Vector2 direction, double dt)
    {
        if (direction == Vector2.Zero) return;

        direction = Vector2.Normalize(direction);

        float speedMultiplier = 1;
        if (HasEffect(StatusEffect.Speedboost)) speedMultiplier = 2;
        Position += direction * _movementSpeed * (float)dt * speedMultiplier;
    }

    public bool IsFiring()
    {
        return _firing;
    }
}