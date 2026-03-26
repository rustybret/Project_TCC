# Creating Custom Controls

In TCC, you add functionality by inheriting from the following interfaces.

| Interface | Description |
|---|---|
| IMove | Specifies the character's movement vector. |
| ITurn | Specifies the character's orientation and update speed. |
| IPriorityLifecycle<IMove> | Behavior when IMove has high priority. |
| IPriorityLifecycle<ITurn> | Behavior when ITurn has high priority. |
| IEarlyUpdateComponent | Update processing for components that depend on Brain timing.<br>Executes before Update with ExecuteOrder=0.<br>Stops when Brain is stopped. |
| IUpdateComponent | Update processing for components that depend on Brain timing.<br>Executes after Update with ExecuteOrder=0.<br>Stops when Brain is stopped. |


## Character Movement

In this section, you'll learn how to control character movement using priorities.

We'll create a Control that handles character movement. This Control will allow the character to move horizontally with WASD and vertically with QE.


First, create the `MyControl` class.

```cs
public class MyControl : MonoBehaviour
{
    public float Speed = 4;

    public void MoveHorizontal(Vector2 input)
    {
    }

    public void MoveVertical(float input)
    {
    }
}
```

To implement character movement, inherit from `IMove`. This interface sets the movement priority and the movement vector used when the priority is highest.

`MoveHorizontal()` and `MoveVertical()` receive input, which is used to calculate `MoveVelocity`. To account for camera orientation, we use `CharacterSettings.CameraYawRotation` to adjust the movement vector relative to the screen.

By setting up this component, the character moves according to the input as long as its `Priority` is higher than other components.

```cs
public class MyControl : MonoBehaviour, IMove
{
    public float Speed = 4;
    
    public int Priority = 0;

    private Vector3 _inputVelocity;
    private CharacterSettings _settings;

    private void Awake()
    {
        TryGetComponent(out _settings);
    }

    // Horizontal movement input
    public void MoveHorizontal(Vector2 input)
    {
        _inputVelocity = new Vector3(input.x, _inputVelocity.y, input.y);
    }

    // Vertical movement input
    public void MoveVertical(float input)
    {
        _inputVelocity.y = input;
    }

    
    int IPriority<IMove>.Priority => Priority;

    Vector3 IMove.MoveVelocity => _settings.CameraYawRotation * _inputVelocity * Speed;
}
```

Next, we'll make the character ignore gravity while this component is active. Specifically, we inherit from `IPriorityLifecycle<IMove>` to receive callbacks when the component gains or loses the highest priority.

We get the `Gravity` component and disable it in `OnAcquireHighestPriority`, then re-enable it in `OnLoseHighestPriority`.

```cs
public class MyControl : MonoBehaviour, IMove, IPriorityLifecycle<IMove>
{
    public float Speed = 4;    
    public int Priority = 0;
    private Vector3 _inputVelocity;

    private Gravity _gravity;// <- new

    private CharacterSettings _settings;

    private void Awake()
    {
        TryGetComponent(out _settings);
        TryGetComponent(out _gravity); // <- new
    }

    public void MoveHorizontal(Vector2 input)
    {
        _inputVelocity = new Vector3(input.x, _inputVelocity.y, input.y);
    }

    public void MoveVertical(float input)
    {
        _inputVelocity.y = input;
    }
    
    int IPriority<IMove>.Priority => Priority;

    Vector3 IMove.MoveVelocity => _settings.CameraYawRotation * _inputVelocity * Speed;
    
    
    void IPriorityLifecycle<IMove>.OnUpdateWithHighestPriority(float deltaTime) { }

    void IPriorityLifecycle<IMove>.OnAcquireHighestPriority()
    {
        _gravity.enabled = false;
    }

    void IPriorityLifecycle<IMove>.OnLoseHighestPriority()
    {
        _gravity.enabled = true;
    }
}
```

## Character Dash

In this section, you'll learn about updating orientation using priorities and updating the priority itself.

We'll create a Control that implements a character dash. This Control performs high-speed movement in a fixed direction, unaffected by other Controls.

`Input(...)` sets the dash direction, and `Dash()` executes the dash in the current input direction.

```cs
public class DashControl : MonoBehaviour
{
    [Header("Settings")]
    public float DashSpeed = 14;        // Dash movement speed
    public float DashDuration = 0.5f;   // Dash duration
    
    public void Input(Vector2 input)
    {
    }

    public void Dash()
    {
    }
}
```

Now we implement the dash logic. We inherit from `IMove` so the character moves only when the priority is highest, but we ensure the priority is active only during the dash.

We also inherit from `IUpdateComponent` and use `IUpdateComponent.OnUpdate(...)` to decelerate. Unlike standard Unity Updates, this runs in either FixedUpdate or Update depending on the Brain's timing.
The execution order for `IUpdateComponent` is specified by `IUpdateComponent.Order`. For example, if you want to use the results of another `IUpdateComponent`, you can control the timing by increasing the Order.


```cs
public class DashControl : MonoBehaviour, IMove, IUpdateComponent
{
    [Header("Priority")]
    public int MovePriority = 0;

    [Header("Settings")]
    public float DashSpeed = 14;
    public float DashDuration = 0.5f;
    
    private IWallCheck _wallCheck; // Wall contact detection
    private CharacterSettings _settings;

    private Vector3 _direction; // Dash direction
    private float _currentSpeed; // Current dash speed
    private float _dashEndTime; // Dash end time
    private Vector2 _input; // Input cache

    private void Awake()
    {
        TryGetComponent(out _wallCheck);
        TryGetComponent(out _settings);
    }

    public void Input(Vector2 input)
    {
        _input = input;
    }

    public void Dash()
    {
        // Don't dash if no direction is specified
        if (_input.sqrMagnitude < 0.5f)
            return;

        // Set dash direction
        _direction = _settings.CameraYawRotation * new Vector3(_input.x, 0, _input.y);

        // Set dash speed
        _currentSpeed = DashSpeed;
        _dashEndTime = Time.time + DashDuration;
    }

    // Enable priority only while the dash is active
    int IPriority<IMove>.Priority => _dashEndTime > Time.time ? MovePriority : 0;

    Vector3 IMove.MoveVelocity => _direction * _currentSpeed;
    
    void IUpdateComponent.OnUpdate(float deltaTime)
    {
        // Process only during dash
        if (_dashEndTime < Time.time)
            return;

        // Stop if hitting a wall
        if (_wallCheck.IsContact)
            Stop();
        
        // Decelerate so that speed reaches zero at DashDuration.
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0, deltaTime * DashSpeed / DashDuration);
    }

    int IUpdateComponent.Order => Order.Control;

    private void Stop()
    {
        _currentSpeed = 0;
        _dashEndTime = 0;
    }
}
```

Finally, we'll make the character face the dash direction during the dash.

Character orientation is set using `ITurn`. Like `IMove`, it works with priorities. `YawAngle` specifies the target direction, and `TurnSpeed` specifies the rotation speed. If `TurnSpeed` is -1, the character faces the target direction instantly.


```cs
public class DashControl : MonoBehaviour, IMove, IUpdateComponent, ITurn
{
    [Header("Priority")]
    public int MovePriority = 0;
    public int TurnPriority = 0;

    [Header("Settings")]
    [Range(-1, 50)]
    public int TurnSpeed = -1;
    public float DashSpeed = 14;
    public float DashDuration = 0.5f;
    
    private Vector3 _direction;
    private IWallCheck _wallCheck;
    private CharacterSettings _settings;

    private float _currentSpeed;
    private float _dashEndTime;
    private float _yawAngle;
    private Vector2 _input;

    private void Awake()
    {
        TryGetComponent(out _wallCheck);
        TryGetComponent(out _settings);
    }

    public void Input(Vector2 input)
    {
        _input = input;
    }

    public void Dash()
    {
        if (_input.sqrMagnitude < 0.5f)
            return;

        _direction = _settings.CameraYawRotation * new Vector3(_input.x, 0, _input.y);
        _currentSpeed = DashSpeed;
        _dashEndTime = Time.time + DashDuration;
        _yawAngle = Vector3.SignedAngle(Vector3.forward, _direction, Vector3.up);
    }

    int IPriority<IMove>.Priority => _dashEndTime > Time.time ? MovePriority : 0;

    Vector3 IMove.MoveVelocity => _direction * _currentSpeed;
    
    void IUpdateComponent.OnUpdate(float deltaTime)
    {
        if (_dashEndTime < Time.time)
            return;
        
        if (_wallCheck.IsContact)
            Stop();
        
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0, deltaTime * DashSpeed / DashDuration);
    }

    private void Stop()
    {
        _currentSpeed = 0;
        _dashEndTime = 0;
    }

    int IUpdateComponent.Order => Order.Control;

    int IPriority<ITurn>.Priority => _dashEndTime > Time.time ? TurnPriority : 0;

    int ITurn.TurnSpeed => TurnSpeed;

    float ITurn.YawAngle => _yawAngle;
}
```

## Moving to Specific Coordinates

This section introduces movement using `IWarp`, which is unaffected by other Effects or Controls.
`IWarp` is useful when you want to reach specific coordinates precisely. `IWarp.Warp(...)` ignores obstacles, while `IWarp.Move(...)` considers intermediate points during movement. The specific behavior depends on the Brain.
When moving with `IWarp`, the specified coordinates take precedence over other Controls or Effects, and Effect states are reset.

`ITransform` is a component that caches and uses Transform data. It caches the Transform at the start of the frame and uses that value. If you set a value, it's reflected immediately.

The following component moves back and forth between two points over a set duration.

```cs
public class WarpControl : MonoBehaviour, IMove, IPriorityLifecycle<IMove>
{
    public int Priority = 15;
    public float Duration = 5;
    public Transform Start, End;

    private IWarp _warp;
    private ITransform _transform;
    private float _timeAmount = 0;
    private Vector3 _velocity;

    private void Awake()
    {
        TryGetComponent(out _warp);
        TryGetComponent(out _transform);
    }

    int IPriority<IMove>.Priority => Priority;

    Vector3 IMove.MoveVelocity => _velocity;

    void IPriorityLifecycle<IMove>.OnUpdateWithHighestPriority(float deltaTime)
    {
        _timeAmount += deltaTime /  Duration;
        _timeAmount %= 1;
        
        var pos = Vector3.Lerp(Start.position, End.position, _timeAmount);

        _velocity = (_transform.Position - pos) / deltaTime;
        _warp.Move(pos);
    }

    void IPriorityLifecycle<IMove>.OnAcquireHighestPriority()
    {
        _timeAmount = 0;
    }

    void IPriorityLifecycle<IMove>.OnLoseHighestPriority() { }
}

```
