"""Run with Blender --disable-autoexec --background input.blend --python this.py -- --output file.obj."""
import argparse
import sys

import bpy


def main():
    parser = argparse.ArgumentParser(description="Export one static source mesh for the shared render benchmark.")
    parser.add_argument("--output", required=True)
    parser.add_argument("--object", help="Object name; defaults to the mesh with the most source vertices.")
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if not meshes:
        raise RuntimeError("The scene has no mesh objects.")
    obj = bpy.context.scene.objects.get(args.object) if args.object else max(meshes, key=lambda item: len(item.data.vertices))
    if obj is None or obj.type != "MESH":
        raise RuntimeError("The selected object is not a mesh.")
    for item in bpy.context.scene.objects:
        item.select_set(False)
    obj.hide_set(False)
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    # Use the source mesh: modifiers, animation, materials and the rest of the scene are excluded.
    bpy.ops.wm.obj_export(
        filepath=args.output,
        export_selected_objects=True,
        apply_modifiers=False,
        export_uv=False,
        export_normals=False,
        export_materials=False,
        export_triangulated_mesh=True,
    )
    print("BENCHMARK_EXPORT", obj.name, len(obj.data.vertices), len(obj.data.polygons), args.output)


main()
