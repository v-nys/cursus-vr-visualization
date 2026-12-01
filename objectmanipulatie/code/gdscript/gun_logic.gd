extends AnimationPlayer

enum State { EMPTY, LIVE, SPENT }

@export var slide_origin: Node3D
@export var slide: Node3D
@export var slide_pickup: XRToolsPickable
@export_range(0.001, 1.0, 0.001) var travel: float = 0.075

@export var magazine_zone: XRToolsSnapZone
@export var loaded_bullet: MeshInstance3D
@export var fired_bullet: MeshInstance3D
@export var casing_spawn_point: Marker3D
@export var casing_scene: PackedScene

var state: State = State.EMPTY

var slide_rest: Vector3
var pickup_rest: Transform3D
var pickup_layer: int

func _ready() -> void:
    slide_rest = slide.position
    pickup_rest = slide_pickup.transform
    pickup_layer = slide_pickup.collision_layer
    var model := get_parent() as XRToolsPickable
    model.picked_up.connect(_on_model_picked_up)
    model.dropped.connect(_on_model_dropped)
    slide_pickup.dropped.connect(_on_slide_dropped)
    model.action_pressed.connect(_on_action)
    magazine_zone.has_picked_up.connect(_on_magazine_picked_up)
    _on_model_dropped(model)
    _update_visuals()

func _on_model_picked_up(model: XRToolsPickable) -> void:
    if model.get_picked_up_by_controller() != null:
        slide_pickup.collision_layer = pickup_layer
        slide_pickup.enabled = true

func _on_model_dropped(_model: XRToolsPickable) -> void:
    slide_pickup.drop()
    slide_pickup.enabled = false
    slide_pickup.collision_layer = 0

func _on_slide_dropped(_pickup: XRToolsPickable) -> void:
    slide.position = slide_rest
    slide_pickup.transform = pickup_rest

func _physics_process(_delta: float) -> void:
    if not slide_pickup.is_picked_up():
        return

    var local_position := slide_origin.to_local(slide_pickup.global_position)
    var pull := maxf(0.0, pickup_rest.origin.z - local_position.z)
    if pull < travel:
        slide.position = slide_rest - Vector3(0.0, 0.0, pull)
        return

    _eject_and_load()
    slide_pickup.drop()

func _eject_and_load() -> void:
    if state != State.EMPTY:
        _eject_casing(state == State.LIVE)
    state = State.EMPTY

    var item := magazine_zone.picked_up_object
    if is_instance_valid(item):
        var magazine := item.get_node_or_null("Magazine") as CourseMagazine
        if magazine != null and magazine.take_round():
            state = State.LIVE
    _update_visuals()

func _on_action(_pickable: Node3D) -> void:
    if state == State.LIVE:
        state = State.SPENT
        _update_visuals()

func _update_visuals() -> void:
    loaded_bullet.visible = state == State.LIVE
    fired_bullet.visible = state == State.SPENT

func _eject_casing(is_live: bool) -> void:
    var casing := casing_scene.instantiate() as RigidBody3D
    (casing.get_node("Bullet") as MeshInstance3D).visible = is_live
    (casing.get_node("Casing") as MeshInstance3D).visible = not is_live
    get_tree().current_scene.add_child(casing)
    casing.global_transform = casing_spawn_point.global_transform
    casing.linear_velocity = casing_spawn_point.global_basis.y.normalized()
    var lifetime := casing.get_node("LifetimeTimer") as Timer
    lifetime.timeout.connect(casing.queue_free)

func _on_magazine_picked_up(_magazine: Node3D) -> void:
    play("LoadMagazine")

func request_eject() -> void:
    if magazine_zone.has_snapped_object() and not is_playing():
        play("EjectMagazine")

func on_magazine_ejected() -> void:
    magazine_zone.drop_object()
