class_name Utils
extends RefCounted


static func reflect_points_h(points: PackedVector2Array) -> PackedVector2Array:
    var reflected_points: PackedVector2Array = []
    for point: Vector2 in points:
        reflected_points.append(Vector2(-point.x, point.y))
    return reflected_points
