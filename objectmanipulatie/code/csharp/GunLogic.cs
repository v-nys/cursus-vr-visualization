using Godot;

public partial class GunLogic : AnimationPlayer
{
    public enum ChamberState { Empty, Live, Spent }

    [Export] public Node3D SlideOrigin { get; set; }
    [Export] public Node3D SlideVisual { get; set; }
    [Export] public RigidBody3D SlidePickup { get; set; }
    [Export(PropertyHint.Range, "0.001,1,0.001")] public float Travel { get; set; } = 0.075f;

    [Export] public Node3D MagazineZone { get; set; }
    [Export] public MeshInstance3D LoadedBullet { get; set; }
    [Export] public MeshInstance3D FiredBullet { get; set; }
    [Export] public Marker3D CasingSpawnPoint { get; set; }
    [Export] public PackedScene CasingScene { get; set; }

    public ChamberState State { get; private set; } = ChamberState.Empty;

    private Vector3 _slideRest;
    private Transform3D _pickupRest;
    private uint _pickupLayer;

    public override void _Ready()
    {
        _slideRest = SlideVisual.Position;
        _pickupRest = SlidePickup.Transform;
        _pickupLayer = SlidePickup.CollisionLayer;

        Node model = GetParent();
        model.Connect("picked_up", Callable.From<Node3D>(OnModelPickedUp));
        model.Connect("dropped", Callable.From<Node3D>(OnModelDropped));
        SlidePickup.Connect("dropped", Callable.From<Node3D>(OnSlideDropped));
        model.Connect("action_pressed", Callable.From<Node3D>(OnAction));
        MagazineZone.Connect("has_picked_up", Callable.From<Node3D>(OnMagazinePickedUp));
        OnModelDropped((Node3D)model);
        UpdateVisuals();
    }

    private void OnModelPickedUp(Node3D model)
    {
        if (model.Call("get_picked_up_by_controller").AsGodotObject() is XRController3D)
        {
            SlidePickup.CollisionLayer = _pickupLayer;
            SlidePickup.Set("enabled", true);
        }
    }

    private void OnModelDropped(Node3D model)
    {
        SlidePickup.Call("drop");
        SlidePickup.Set("enabled", false);
        SlidePickup.CollisionLayer = 0;
    }

    private void OnSlideDropped(Node3D pickup)
    {
        SlideVisual.Position = _slideRest;
        SlidePickup.Transform = _pickupRest;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!SlidePickup.Call("is_picked_up").AsBool())
            return;

        Vector3 localPosition = SlideOrigin.ToLocal(SlidePickup.GlobalPosition);
        float pull = Mathf.Max(0.0f, _pickupRest.Origin.Z - localPosition.Z);
        if (pull < Travel)
        {
            SlideVisual.Position = _slideRest - new Vector3(0, 0, pull);
            return;
        }

        EjectAndLoad();
        SlidePickup.Call("drop");
    }

    private void EjectAndLoad()
    {
        if (State != ChamberState.Empty)
            EjectCasing(State == ChamberState.Live);
        State = ChamberState.Empty;

        var item = MagazineZone.Get("picked_up_object").AsGodotObject() as Node;
        if (GodotObject.IsInstanceValid(item))
        {
            var magazine = item.GetNodeOrNull<Magazine>("Magazine");
            if (magazine != null && magazine.TakeRound())
                State = ChamberState.Live;
        }
        UpdateVisuals();
    }

    private void OnAction(Node3D pickable)
    {
        if (State == ChamberState.Live)
        {
            State = ChamberState.Spent;
            UpdateVisuals();
        }
    }

    private void UpdateVisuals()
    {
        LoadedBullet.Visible = State == ChamberState.Live;
        FiredBullet.Visible = State == ChamberState.Spent;
    }

    private void EjectCasing(bool isLive)
    {
        var casing = CasingScene.Instantiate<RigidBody3D>();
        casing.GetNode<MeshInstance3D>("Bullet").Visible = isLive;
        casing.GetNode<MeshInstance3D>("Casing").Visible = !isLive;
        GetTree().CurrentScene.AddChild(casing);
        casing.GlobalTransform = CasingSpawnPoint.GlobalTransform;
        casing.LinearVelocity = CasingSpawnPoint.GlobalBasis.Y.Normalized();
        casing.GetNode<Timer>("LifetimeTimer").Timeout += casing.QueueFree;
    }

    private void OnMagazinePickedUp(Node3D magazine)
    {
        Play("LoadMagazine");
    }

    public void RequestEject()
    {
        if (MagazineZone.Call("has_snapped_object").AsBool() && !IsPlaying())
            Play("EjectMagazine");
    }

    public void OnMagazineEjected()
    {
        MagazineZone.Call("drop_object");
    }
}
