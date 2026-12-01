extends AnimationPlayer

@export var magazine_zone: XRToolsSnapZone

func _ready() -> void:
    magazine_zone.has_picked_up.connect(_on_magazine_picked_up)

func _on_magazine_picked_up(_magazine: Node3D) -> void:
    play("LoadMagazine")

func request_eject() -> void:
    if magazine_zone.has_snapped_object() and not is_playing():
        play("EjectMagazine")

func on_magazine_ejected() -> void:
    magazine_zone.drop_object()
