# -*- coding: utf-8 -*-
# JOSE FINAL -> UNITY
# Blender: Scripting > Open > seleccionar este archivo > Run Script.
import bpy, os, shutil, traceback
from pathlib import Path

def safe_name(value):
    value = value.strip().replace("\\\\", "_").replace("/", "_")
    return "".join(c if c.isalnum() or c in "._- " else "_" for c in value).strip(" .")

def main():
    if not bpy.data.filepath:
        raise RuntimeError("Guarda primero JoseFinal.blend.")

    blend_path = Path(bpy.data.filepath).resolve()
    out_dir = blend_path.parent
    tex_dir = out_dir / "Textures"
    tex_dir.mkdir(exist_ok=True)

    report = [
        "JOSE FINAL - EXPORTACIÓN PARA UNITY",
        "Archivo origen: " + str(blend_path),
        ""
    ]

    # Identificar imágenes enlazadas a materiales.
    used_images = set()
    for material in bpy.data.materials:
        if material.use_nodes and material.node_tree:
            for node in material.node_tree.nodes:
                if node.type == 'TEX_IMAGE' and getattr(node, "image", None):
                    used_images.add(node.image)

    reserved = set()
    for image in bpy.data.images:
        if image.source != 'FILE':
            continue
        if image not in used_images and not image.packed_file:
            continue

        original_path = image.filepath
        original_raw = image.filepath_raw
        source_name = Path(original_raw or original_path or image.name).name
        source_name = safe_name(source_name)
        path_obj = Path(source_name)
        stem = path_obj.stem
        ext = path_obj.suffix.lower() if path_obj.suffix else ".png"

        # Conservar nombres distintos para imágenes duplicadas.
        if image.name.endswith(".001") and not stem.endswith("_001"):
            stem += "_001"
        filename = stem + ext
        counter = 1
        while filename.lower() in reserved:
            filename = f"{stem}_{counter}{ext}"
            counter += 1
        reserved.add(filename.lower())
        dest = tex_dir / filename

        try:
            if image.packed_file or image.has_data:
                image.filepath_raw = str(dest)
                if ext in (".jpg", ".jpeg"):
                    image.file_format = 'JPEG'
                else:
                    image.file_format = 'PNG'
                    if ext not in (".png", ".jpg", ".jpeg"):
                        dest = dest.with_suffix(".png")
                        filename = dest.name
                image.save()
                if not dest.exists():
                    raise RuntimeError("Blender no creó la textura.")
            else:
                resolved = bpy.path.abspath(original_path)
                if not os.path.isfile(resolved):
                    raise FileNotFoundError(resolved)
                shutil.copy2(resolved, dest)

            # Referencia relativa para el FBX.
            image.filepath = bpy.path.relpath(str(dest))
            report.append("TEXTURA OK: " + dest.name)
        except Exception as exc:
            report.append("TEXTURA NO EXPORTADA: " + image.name + " | " + str(exc))

    # Elegir el armature que realmente controla más mallas.
    scene_objects = list(bpy.context.scene.objects)
    armatures = [obj for obj in scene_objects if obj.type == 'ARMATURE']
    if not armatures:
        raise RuntimeError("No se encontró ningún Armature.")

    def score(arm):
        total = 0
        for obj in scene_objects:
            if obj.type == 'MESH':
                if obj.parent == arm:
                    total += 2
                for mod in obj.modifiers:
                    if mod.type == 'ARMATURE' and mod.object == arm:
                        total += 3
        return total

    armature = max(armatures, key=score)
    meshes = [obj for obj in scene_objects if obj.type == 'MESH' and not obj.hide_render]
    if not meshes:
        raise RuntimeError("No se encontraron mallas para exportar.")

    if bpy.context.object and bpy.context.object.mode != 'OBJECT':
        bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.object.select_all(action='DESELECT')

    export_objects = [armature] + meshes
    for obj in export_objects:
        obj.hide_set(False)
        obj.select_set(True)
    bpy.context.view_layer.objects.active = armature

    try:
        bpy.ops.preferences.addon_enable(module="io_scene_fbx")
    except Exception:
        pass

    if not hasattr(bpy.ops.export_scene, "fbx"):
        raise RuntimeError("No está disponible el exportador FBX de Blender.")

    has_animation = bool(
        armature.animation_data and
        (armature.animation_data.action or len(armature.animation_data.nla_tracks) > 0)
    )

    kwargs = {
        "filepath": str(out_dir / "JoseFinal.fbx"),
        "check_existing": False,
        "use_selection": True,
        "object_types": {'ARMATURE', 'MESH'},
        "use_mesh_modifiers": True,
        "mesh_smooth_type": 'FACE',
        "use_subsurf": False,
        "use_armature_deform_only": False,
        "add_leaf_bones": False,
        "primary_bone_axis": 'Y',
        "secondary_bone_axis": 'X',
        "bake_anim": has_animation,
        "bake_anim_use_all_bones": True,
        "bake_anim_use_nla_strips": True,
        "bake_anim_use_all_actions": False,
        "bake_anim_force_startend_keying": True,
        "bake_anim_step": 1.0,
        "bake_anim_simplify_factor": 1.0,
        "path_mode": 'COPY',
        "embed_textures": True,
        "apply_unit_scale": True,
        "apply_scale_options": 'FBX_SCALE_ALL',
        "axis_forward": '-Z',
        "axis_up": 'Y',
        "use_custom_props": False,
    }
    available = set(bpy.ops.export_scene.fbx.get_rna_type().properties.keys())
    kwargs = {k: v for k, v in kwargs.items() if k in available}
    result = bpy.ops.export_scene.fbx(**kwargs)
    fbx_path = out_dir / "JoseFinal.fbx"
    if 'FINISHED' not in result or not fbx_path.exists():
        raise RuntimeError("No se ha podido confirmar la creación de JoseFinal.fbx.")

    report += [
        "",
        "ARMATURE: " + armature.name,
        "MALLAS EXPORTADAS:"
    ]
    report.extend(" - " + obj.name for obj in meshes)
    report += [
        "",
        "FBX: JoseFinal.fbx",
        "Animación incluida: " + ("sí" if has_animation else "no"),
        "Texturas: carpeta Textures/; FBX exportado con copia/incrustación de texturas."
    ]
    (out_dir / "Materiales_y_objetos.txt").write_text("\\n".join(report), encoding="utf-8")

    print("[JOSE UNITY] Exportación terminada:", fbx_path)
    bpy.context.window_manager.popup_menu(
        lambda self, context: self.layout.label(text="JoseFinal.fbx creado correctamente"),
        title="JoseFinal - Unity",
        icon='INFO'
    )

try:
    main()
except Exception as exc:
    traceback.print_exc()
    message = str(exc)[:120]
    bpy.context.window_manager.popup_menu(
        lambda self, context: self.layout.label(text=message),
        title="Error exportando JoseFinal",
        icon='ERROR'
    )
    raise
