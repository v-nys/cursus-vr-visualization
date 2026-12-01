using Godot;

public partial class MagazineAnimation : AnimationPlayer
{
    [Export] public Node3D MagazineZone { get; set; }

    public override void _Ready()
    {
        MagazineZone.Connect("has_picked_up", Callable.From<Node3D>(OnMagazinePickedUp));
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
