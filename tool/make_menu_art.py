"""Renders the menu art (feature icons, chip piles, room pictures) with Blender, from models built here in code.

Run:  /Applications/Blender.app/Contents/MacOS/Blender -b -P tool/make_menu_art.py -- [name ...]
No names renders everything. Output: Unity/Assets/Resources/Menu/<name>.png
"""
import math
import os
import random
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "Unity/Assets/Resources/Menu")
FONT = os.path.join(ROOT, "Unity/Assets/Resources/Fonts/BigShoulders-Bold.ttf")


def card_texture(rank, suit, path):
    """A plain card face: rank and suit in two corners, one large pip."""
    from PIL import Image, ImageDraw, ImageFont
    w, h = 500, 720
    im = Image.new("RGB", (w, h), (252, 250, 247))
    d = ImageDraw.Draw(im)
    ink = (200, 20, 38) if suit in "HD" else (18, 18, 24)
    f = ImageFont.truetype(FONT, 190)

    def pip(cx, cy, s):
        if suit == "D":
            d.polygon([(cx, cy - s), (cx + s * .74, cy), (cx, cy + s), (cx - s * .74, cy)], fill=ink)
        elif suit == "H":
            pts = [(cx + s * (16 * math.sin(t) ** 3) / 17, cy - s * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) / 15)
                   for t in [i * math.pi / 60 for i in range(120)]]
            d.polygon(pts, fill=ink)
        elif suit == "S":
            pts = [(cx + s * (16 * math.sin(t) ** 3) / 17, cy + s * .82 * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) / 15 - s * .1)
                   for t in [i * math.pi / 60 for i in range(120)]]
            d.polygon(pts, fill=ink)
            d.polygon([(cx, cy + s * .2), (cx + s * .34, cy + s), (cx - s * .34, cy + s)], fill=ink)
        else:
            for dx, dy in ((0, -.45), (-.48, .22), (.48, .22)):
                q = s * .47
                d.ellipse([cx + dx * s - q, cy + dy * s - q, cx + dx * s + q, cy + dy * s + q], fill=ink)
            d.polygon([(cx, cy), (cx + s * .34, cy + s), (cx - s * .34, cy + s)], fill=ink)

    def corner():
        d.text((88, 108), rank, font=f, fill=ink, anchor="mm")
        pip(88, 238, 48)
    corner()
    im2 = im.rotate(180)
    im.paste(im2.crop((w // 2, h // 2, w, h)), (w // 2, h // 2))
    d = ImageDraw.Draw(im)
    pip(w // 2, h // 2, 108)
    im.save(path)


if sys.argv[1:2] == ["--card"]:  # Blender's own Python has no Pillow, so it calls this file with the system's
    card_texture(*sys.argv[2:5])
    sys.exit()

import bmesh  # noqa: E402
import bpy  # noqa: E402
from mathutils import Matrix, Vector  # noqa: E402

RED, DEEP_RED, CREAM = (0.72, 0.02, 0.05), (0.32, 0.01, 0.03), (0.93, 0.88, 0.8)
GOLD, GREEN, BLUE = (1.0, 0.66, 0.13), (0.02, 0.33, 0.16), (0.02, 0.13, 0.62)
PURPLE, BLACK, STEEL = (0.22, 0.05, 0.55), (0.02, 0.02, 0.025), (0.75, 0.78, 0.84)
ORANGE, WHITE, WOOD = (0.95, 0.26, 0.03), (0.95, 0.95, 0.95), (0.13, 0.035, 0.015)


# ---- scene ------------------------------------------------------------------------------------------

def reset(width, height, transparent=True, samples=48):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    s.render.engine = "CYCLES"
    prefs = bpy.context.preferences.addons["cycles"].preferences
    try:
        prefs.compute_device_type = "METAL"
        prefs.get_devices()
        for d in prefs.devices:
            d.use = True
        s.cycles.device = "GPU"
    except TypeError:
        s.cycles.device = "CPU"
    s.cycles.samples = samples
    s.cycles.use_denoising = True
    s.render.resolution_x, s.render.resolution_y = width, height
    s.render.film_transparent = transparent
    s.render.image_settings.file_format = "PNG"
    s.render.image_settings.color_mode = "RGBA" if transparent else "RGB"
    s.view_settings.view_transform = "Standard"
    world = bpy.data.worlds.new("World")
    s.world = world
    world.use_nodes = True
    bg = next(n for n in world.node_tree.nodes if n.type == "BACKGROUND")
    bg.inputs["Color"].default_value = (0.62, 0.55, 0.56, 1)
    bg.inputs["Strength"].default_value = 0.55 if transparent else 0.06
    return s


def camera(loc, target, lens=70, ortho=None, focus=None, fstop=1.2):
    cam = bpy.data.cameras.new("Cam")
    cam.lens = lens
    if ortho:
        cam.type, cam.ortho_scale = "ORTHO", ortho
    obj = bpy.data.objects.new("Cam", cam)
    bpy.context.collection.objects.link(obj)
    obj.location = loc
    obj.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    if focus is not None:
        cam.dof.use_dof = True
        cam.dof.focus_distance = (Vector(focus) - Vector(loc)).length
        cam.dof.aperture_fstop = fstop
    bpy.context.scene.camera = obj


def light(loc, target, size, power, color=(1, 1, 1)):
    data = bpy.data.lights.new("Area", "AREA")
    data.size, data.energy, data.color = size, power, color
    obj = bpy.data.objects.new("Area", data)
    bpy.context.collection.objects.link(obj)
    obj.location = loc
    obj.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()


def studio():
    """The same light on every icon: a warm key from the upper left, a cool fill and a hot rim."""
    light((-4, -5, 6), (0, 0, 0), 3.0, 330, (1, 0.95, 0.86))
    light((5, -4, 2), (0, 0, 0), 4.0, 110, (0.8, 0.86, 1))
    light((2, 5, 5), (0, 0, 0), 3.0, 520, (1, 0.82, 0.6))
    light((0, -7, 0.4), (0, 0, 0), 5.0, 70)
    camera((0, -9.5, 4.2), (0, 0, 0), ortho=3.0)


# ---- materials and meshes ---------------------------------------------------------------------------

def mat(color, metal=0.0, rough=0.32, coat=0.6, glow=0.0):
    m = bpy.data.materials.new("M")
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = (*color, 1)
    b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    b.inputs["Coat Weight"].default_value = coat
    b.inputs["Coat Roughness"].default_value = 0.08
    if glow:
        b.inputs["Emission Color"].default_value = (*color, 1)
        b.inputs["Emission Strength"].default_value = glow
    return m


def gold():
    return mat(GOLD, metal=1.0, rough=0.2, coat=0.3, glow=0.16)  # a breath of its own light, or upright faces reflect the dark and go brown


def steel():
    return mat(STEEL, metal=1.0, rough=0.24, coat=0.3)


def add(mesh, materials, loc=(0, 0, 0), rot=(0, 0, 0), scale=(1, 1, 1), bevel=0.0, segments=4, smooth=True, subsurf=0):
    obj = bpy.data.objects.new("O", mesh)
    bpy.context.collection.objects.link(obj)
    for m in materials if isinstance(materials, (list, tuple)) else [materials]:
        mesh.materials.append(m)
    obj.location, obj.rotation_euler, obj.scale = loc, rot, scale
    if smooth:
        mesh.polygons.foreach_set("use_smooth", [True] * len(mesh.polygons))
    if bevel:
        mod = obj.modifiers.new("Bevel", "BEVEL")
        mod.width, mod.segments, mod.limit_method = bevel, segments, "ANGLE"
        mod.harden_normals = True
    if subsurf:
        mod = obj.modifiers.new("Sub", "SUBSURF")
        mod.levels = mod.render_levels = subsurf
    return obj


def mesh_from(build):
    bm = bmesh.new()
    build(bm)
    me = bpy.data.meshes.new("Mesh")
    bm.normal_update()
    bm.to_mesh(me)
    bm.free()
    return me


def box(size, m, loc=(0, 0, 0), rot=(0, 0, 0), bevel=0.08):
    me = mesh_from(lambda bm: bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Diagonal((*size, 1))))
    return add(me, m, loc, rot, bevel=bevel)


def ball(r, m, loc=(0, 0, 0), scale=(1, 1, 1)):
    me = mesh_from(lambda bm: bmesh.ops.create_uvsphere(bm, u_segments=48, v_segments=32, radius=r))
    return add(me, m, loc, scale=scale)


def ring(r, tube, m, loc=(0, 0, 0), rot=(0, 0, 0), scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_torus_add(major_radius=r, minor_radius=tube, major_segments=64, minor_segments=20)
    o = bpy.context.object
    o.location, o.rotation_euler, o.scale = loc, rot, scale
    o.data.materials.append(m)
    o.data.polygons.foreach_set("use_smooth", [True] * len(o.data.polygons))
    return o


def lathe(profile, m, loc=(0, 0, 0), rot=(0, 0, 0), n=72, bevel=0.0, pick=None):
    """Spins (radius, height) points around Z. `pick(band, step)` chooses a material slot per face."""
    def build(bm):
        rows = []
        for r, z in profile:
            rows.append([bm.verts.new((0, 0, z))] if r == 0 else
                        [bm.verts.new((r * math.cos(2 * math.pi * i / n), r * math.sin(2 * math.pi * i / n), z)) for i in range(n)])
        for band, (a, b) in enumerate(zip(rows, rows[1:])):
            for i in range(n):
                j = (i + 1) % n
                loop = [a[0] if len(a) == 1 else a[i], b[0] if len(b) == 1 else b[i],
                        None if len(b) == 1 else b[j], None if len(a) == 1 else a[j]]
                f = bm.faces.new([v for v in loop if v is not None])
                if pick:
                    f.material_index = pick(band, i)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add(mesh_from(build), m, loc, rot, bevel=bevel, segments=3)


def prism(points, depth, m, loc=(0, 0, 0), rot=(0, 0, 0), bevel=0.05, scale=(1, 1, 1)):
    """A flat outline in XZ, given thickness along Y (toward and away from the camera)."""
    def build(bm):
        front = [bm.verts.new((x, -depth / 2, z)) for x, z in points]
        back = [bm.verts.new((x, depth / 2, z)) for x, z in points]
        bm.faces.new(front)
        bm.faces.new(list(reversed(back)))
        for i in range(len(points)):
            j = (i + 1) % len(points)
            bm.faces.new([front[j], front[i], back[i], back[j]])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add(mesh_from(build), m, loc, rot, scale=scale, bevel=bevel)


def star(outer, inner, n=5):
    return [((outer if i % 2 == 0 else inner) * math.sin(math.pi * i / n),
             (outer if i % 2 == 0 else inner) * math.cos(math.pi * i / n)) for i in range(2 * n)]


def rounded(w, h, r, n=8):
    pts = []
    for cx, cz, start in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 90), (-w / 2 + r, -h / 2 + r, 180), (w / 2 - r, -h / 2 + r, 270)):
        for i in range(n + 1):
            a = math.radians(start + 90 * i / n)
            pts.append((cx + r * math.cos(a), cz + r * math.sin(a)))
    return pts


# ---- casino pieces ----------------------------------------------------------------------------------

def chip(color, loc=(0, 0, 0), rot=(0, 0, 0), r=1.0, h=0.26, spot=CREAM, centre=None, golden=False):
    """A clay chip: six edge spots, a pale ring, and a centre in its own colour."""
    body = gold() if golden else mat(color, rough=0.38, coat=0.35)
    mats = [body, mat(spot, rough=0.4, coat=0.3), mat(centre or tuple(min(1, c * 1.5 + 0.03) for c in color), rough=0.3, coat=0.5), gold()]
    prof = [(0, 1), (0.5, 1), (0.54, 1.04), (0.6, 1.04), (0.64, 1), (0.95, 1), (1, 0.82), (1, -0.82), (0.95, -1), (0.64, -1), (0, -1)]
    prof = [(a * r, b * h / 2) for a, b in prof]

    def pick(band, i):
        spotted = (i % 12) in (0, 1, 2, 3)
        if band == 0:
            return 2
        if band in (1, 2, 3):
            return 3
        return 1 if spotted else 0
    return lathe(prof, mats, loc, rot, n=72, pick=pick)


def stack(colors, x, y, z=0.0, r=0.5, seed=0):
    rnd = random.Random(seed)
    h = r * 0.27
    for i, c in enumerate(colors):
        golden = c == GOLD
        chip(c, (x + rnd.uniform(-.03, .03) * r * 2, y + rnd.uniform(-.03, .03) * r * 2, z + h * (i + 0.5)),
             (0, 0, rnd.uniform(0, 6)), r=r, h=h * 0.96, golden=False, centre=(1, .75, .3) if golden else None)


def playing_card(rank, suit, loc, rot, w=1.0):
    """A thin rounded slab with a printed face toward -Y."""
    tex = os.path.join(bpy.app.tempdir, f"card_{rank}{suit}.png")
    if not os.path.exists(tex):
        subprocess.run(["/usr/bin/python3", os.path.abspath(__file__), "--card", rank, suit, tex], check=True)
    h = w * 1.44
    m = bpy.data.materials.new("Card")
    m.use_nodes = True
    nt = m.node_tree
    b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Roughness"].default_value = 0.35
    b.inputs["Coat Weight"].default_value = 0.4
    img = nt.nodes.new("ShaderNodeTexImage")
    img.image = bpy.data.images.load(tex)
    nt.links.new(img.outputs["Color"], b.inputs["Base Color"])
    o = prism(rounded(w, h, w * 0.08), 0.03 * w, [mat((0.97, 0.96, 0.94)), m], loc, rot, bevel=0)
    o.data.polygons.foreach_set("use_smooth", [False] * len(o.data.polygons))
    uv = o.data.uv_layers.new(name="UV")
    for p in o.data.polygons:
        if p.normal.y < -0.9:
            p.material_index = 1
            for li in p.loop_indices:
                v = o.data.vertices[o.data.loops[li].vertex_index].co
                uv.data[li].uv = (v.x / w + 0.5, v.z / h + 0.5)
    return o


# ---- icons ------------------------------------------------------------------------------------------

def gift():
    red, au = mat(RED, rough=0.28), gold()
    box((1.7, 1.7, 1.15), red, (0, 0, -0.45), (0, 0, 0.5), 0.07)
    box((1.88, 1.88, 0.36), red, (0, 0, 0.3), (0, 0, 0.5), 0.07)
    for s in ((0.36, 1.73, 1.18), (1.73, 0.36, 1.18)):
        box(s, au, (0, 0, -0.45), (0, 0, 0.5), 0.02)
    for s in ((0.38, 1.92, 0.4), (1.92, 0.38, 0.4)):
        box(s, au, (0, 0, 0.3), (0, 0, 0.5), 0.02)
    for side in (-1, 1):
        ring(0.32, 0.11, au, (side * 0.38, -0.05, 0.75), (math.radians(80), side * math.radians(28), 0), (1.25, 0.85, 1.4))
    ball(0.17, au, (0, -0.1, 0.62))


def missions():
    tilt = (math.radians(68), 0, math.radians(18))
    bands = [mat(RED), mat(CREAM), gold()]
    prof = [(0, .16), (.22, .16), (.24, .13), (.5, .13), (.52, .1), (.78, .1), (.8, .07), (1.08, .07), (1.12, .12), (1.26, .12), (1.3, 0), (1.26, -.14), (0, -.14)]
    lathe(prof, bands, (-0.08, 0, -0.08), tilt, pick=lambda b, i: 0 if b < 2 else 1 if b < 4 else 0 if b < 6 else 1 if b < 8 else 2)
    # The dart stands out of the bull toward the upper right.
    au, shaft = gold(), steel()
    direction = Vector((0.75, -0.75, 0.72)).normalized()
    q = direction.to_track_quat("Z", "Y").to_euler()
    base = Vector((-0.08, -0.15, -0.02))
    lathe([(0, 0), (.035, .12), (.035, .5), (.1, .55), (.1, 1.0), (.05, 1.05), (.05, 1.4), (0, 1.4)], [shaft, au], base, q, n=32, pick=lambda b, i: 1 if 2 < b < 5 else 0)
    for a in range(4):
        f = prism([(0, 0), (.27, .17), (.27, .52), (0, .42)], 0.03, mat(BLUE), bevel=0.01)
        f.matrix_world = Matrix.Translation(base + direction * 1.12) @ q.to_matrix().to_4x4() @ Matrix.Rotation(math.pi / 2 * a + .6, 4, "Z")


def trophy():
    au = gold()
    lathe([(0, .1), (.12, .1), (.2, -.05), (.42, .05), (.68, .4), (.78, .85), (.8, 1.18), (.86, 1.24), (.8, 1.28), (.72, 1.2), (.7, .85), (.6, .45), (0, .2)], au)
    lathe([(0, .2), (.1, .15), (.09, -.2), (.16, -.32), (.1, -.42), (.3, -.62), (.5, -.68), (0, -.7)], au)
    lathe([(0, -.68), (.6, -.68), (.64, -.74), (.68, -1.12), (.74, -1.2), (.74, -1.3), (0, -1.3)], mat(WOOD, rough=.25))
    for side in (-1, 1):
        ring(.36, .075, au, (side * .88, 0, .72), (math.pi / 2, 0, 0), (.9, 1.15, 1))
    prism(star(.32, .14), .12, mat(RED), (0, -.78, .74), (math.radians(-8), 0, 0), .03)


def season():
    hexa = [(1.18 * math.sin(math.radians(60 * i)), 1.18 * math.cos(math.radians(60 * i))) for i in range(6)]
    prism(hexa, .3, gold(), rot=(math.radians(-8), 0, 0), bevel=.1)
    prism([(x * .84, z * .84) for x, z in hexa], .12, mat(PURPLE, rough=.22), (0, -.17, .02), (math.radians(-8), 0, 0), .05)
    prism(star(.68, .3), .3, gold(), (0, -.27, .02), (math.radians(-8), 0, math.radians(0)), .07)


def shop():
    box((1.75, 1.0, 1.25), mat(CREAM), (0, .1, -.5), bevel=.05)
    box((2.0, 1.2, .2), mat(WOOD), (0, .1, -1.15), bevel=.05)
    box((.52, .1, .86), mat(BLUE, rough=.15), (.42, -.42, -.62), bevel=.03)
    box((.72, .1, .56), mat((.25, .65, .95), rough=.1), (-.36, -.42, -.48), bevel=.03)
    strips = 7
    w = 2.2 / strips
    for i in range(strips):
        m = mat(RED if i % 2 == 0 else WHITE)
        x = -1.1 + w * (i + .5)
        o = box((w * 1.0, 1.15, .13), m, (x, -.35, .55), (math.radians(34), 0, 0), .02)
        lathe([(0, .07), (w * .5, .07), (w * .5, -.07), (0, -.07)], m, (x, -.83, .22), (math.radians(90), 0, 0), n=40, bevel=.02)
    box((2.2, .6, .22), gold(), (0, .22, .92), bevel=.06)
    chip(GREEN, (0, -.12, 1.0), (math.radians(82), 0, 0), r=.42, h=.14)


def play():
    playing_card("K", "H", (.38, .1, .02), (0, math.radians(14), math.radians(-4)), 1.35)
    playing_card("A", "S", (-.32, -.12, .05), (0, math.radians(-12), math.radians(4)), 1.35)
    chip(RED, (.48, -.75, -.5), (math.radians(70), 0, math.radians(14)), r=.6, h=.2)


def bust(color, x, y, s):
    m = mat(color, rough=.28)
    ball(.42 * s, m, (x, y, .5 * s))
    lathe([(0, .55), (.2, .54), (.48, .42), (.66, .18), (.72, -.1), (.72, -.42), (.66, -.5), (0, -.5)], m, (x, y, -.62 * s)).scale = (s, s * .7, s)


def friends():
    bust(BLUE, .5, .5, 1.05)
    bust(ORANGE, -.38, -.35, 1.12)


def stats():
    box((2.3, .9, .18), mat(WOOD), (0, 0, -1.05), bevel=.06)
    for i, (h, m) in enumerate(((.75, mat(BLUE)), (1.25, mat(GREEN)), (1.85, gold()))):
        box((.52, .55, h), m, (-.7 + .7 * i, 0, -.96 + h / 2), bevel=.07)


def gear():
    # A ring of teeth round a real hole: the band is built as quads so the middle stays open.
    n, st = 96, steel()

    def build(bm):
        def r_out(i):
            phase = (i / n * 8) % 1
            return 1.24 if .29 < phase < .71 else .98
        rows = []
        for y in (-.2, .2):
            rows.append([(bm.verts.new((.46 * math.cos(2 * math.pi * i / n), y, .46 * math.sin(2 * math.pi * i / n))),
                          bm.verts.new((r_out(i) * math.cos(2 * math.pi * i / n), y, r_out(i) * math.sin(2 * math.pi * i / n)))) for i in range(n)])
        f, k = rows
        for i in range(n):
            j = (i + 1) % n
            for loop in ([f[i][0], f[j][0], f[j][1], f[i][1]], [k[i][1], k[j][1], k[j][0], k[i][0]],
                         [f[i][1], f[j][1], k[j][1], k[i][1]], [f[j][0], f[i][0], k[i][0], k[j][0]]):
                bm.faces.new(loop)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    add(mesh_from(build), st, rot=(math.radians(-14), 0, 0), bevel=.05, segments=3)
    ring(.62, .1, gold(), (0, -.2, .05), (math.radians(76), 0, 0))


def lock():
    au, st = gold(), steel()
    prism(rounded(1.7, 1.35, .22), .62, au, (0, 0, -.42), (math.radians(-6), 0, 0), .1)
    ring(.5, .13, st, (0, 0, .42), (math.pi / 2, 0, 0), (1, 1.25, 1))
    k = mat(BLACK)
    lathe([(0, .04), (.17, .04), (.17, -.04), (0, -.04)], k, (0, -.32, -.3), (math.radians(84), 0, 0), n=40)
    prism([(-.07, .05), (.07, .05), (.12, -.38), (-.12, -.38)], .08, k, (0, -.35, -.34), bevel=.01)


def video():
    prism(rounded(2.15, 1.55, .3), .4, mat(RED, rough=.22), (0, 0, .12), (math.radians(-8), 0, 0), .1)
    prism(rounded(1.8, 1.2, .2), .1, mat(DEEP_RED, rough=.2), (0, -.2, .15), (math.radians(-8), 0, 0), .03)
    prism([(-.3, .42), (.46, 0), (-.3, -.42)], .22, mat(WHITE), (0, -.32, .17), (math.radians(-8), 0, 0), .07)
    chip(GOLD, (.78, -.6, -.72), (math.radians(68), 0, math.radians(12)), r=.5, h=.17, centre=(1, .8, .35))


def medal():
    rib, rib2 = mat(BLUE), mat(RED)
    prism([(-.62, 1.3), (-.1, 1.3), (.22, .1), (-.18, .1)], .08, rib, (0, .1, 0), bevel=.015)
    prism([(.62, 1.3), (.1, 1.3), (-.22, .1), (.18, .1)], .08, rib2, (0, 0, 0), bevel=.015)
    tilt = (math.radians(80), 0, 0)
    lathe([(0, .06), (.62, .06), (.66, .14), (.78, .14), (.84, .04), (.84, -.1), (0, -.1)], gold(), (0, -.12, -.42), tilt)
    prism(star(.46, .2), .14, gold(), (0, -.28, -.4), (math.radians(-10), 0, 0), .04)


def crown():
    au, n, pts = gold(), 5, []

    def build(bm):
        steps = 60
        top, bot = [], []
        for i in range(steps):
            a = 2 * math.pi * i / steps
            peak = abs(((i / steps * n) % 1) - .5) * 2
            r = .95 + .22 * peak
            top.append(bm.verts.new((r * math.cos(a), r * math.sin(a), -.1 + .95 * peak)))
            bot.append(bm.verts.new((.86 * math.cos(a), .86 * math.sin(a), -.7)))
        for i in range(steps):
            j = (i + 1) % steps
            bm.faces.new([bot[i], bot[j], top[j], top[i]])
    o = add(mesh_from(build), au)
    mod = o.modifiers.new("S", "SOLIDIFY")
    mod.thickness = .09
    ring(.88, .12, au, (0, 0, -.68))
    for i in range(n):
        a = 2 * math.pi * i / n
        ball(.14, mat(RED, rough=.12), (1.17 * math.cos(a), 1.17 * math.sin(a), .95))
    for i in range(8):
        a = 2 * math.pi * i / 8 + .2
        ball(.1, mat(BLUE if i % 2 else RED, rough=.1), (.98 * math.cos(a), .98 * math.sin(a), -.67))


def coin():
    chip(GOLD, (0, 0, 0), (math.radians(62), 0, math.radians(10)), r=1.28, h=.36, centre=(1, .8, .35))


def envelope():
    prism(rounded(2.3, 1.55, .14), .22, mat(CREAM), rot=(math.radians(-6), 0, 0), bevel=.05)
    prism([(-1.08, .68), (1.08, .68), (0, -.22)], .1, mat((1, .97, .9)), (0, -.17, 0), (math.radians(-6), 0, 0), .04)
    prism(rounded(.62, .62, .3), .12, mat(RED), (0, -.27, -.12), (math.radians(-6), 0, 0), .04)
    prism([(p[0] * .5, p[1] * .5) for p in star(.38, .16)], .1, gold(), (0, -.34, -.12), (math.radians(-6), 0, 0), .02)


PILE = {1: [2], 2: [3, 1], 3: [4, 2], 4: [4, 3, 2], 5: [6, 4, 3], 6: [7, 5, 4, 2], 7: [9, 7, 6, 4, 3]}
SPOTS = [(0, .15), (-.72, -.2), (.7, -.25), (-.05, -.85), (.72, .62)]
PILE_COLORS = [GOLD, RED, BLUE, GREEN, PURPLE]


def pile(day):
    s = {1: .72, 2: .64, 3: .62, 4: .56, 5: .53, 6: .5, 7: .46}[day]
    spots = SPOTS if len(PILE[day]) > 2 else [(-.38, 0), (.42, -.2)] if len(PILE[day]) == 2 else [(0, 0)]
    for i, n in enumerate(PILE[day]):
        x, y = spots[i]
        k = s / .46 if len(PILE[day]) < 3 else s / .5
        stack([PILE_COLORS[i]] * n, x * k, y * k, -.85 if day > 2 else -.4, r=s, seed=day * 7 + i)
    if day == 7:
        chip(GOLD, (-1.02, -.62, -.6), (math.radians(74), 0, math.radians(-24)), r=.4, h=.12, centre=(1, .8, .35))


# ---- room pictures ----------------------------------------------------------------------------------

def cloth(color):
    m = mat(color, rough=.95, coat=0)
    nt = m.node_tree
    b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    noise = nt.nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 260
    bump = nt.nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value = .25
    nt.links.new(noise.outputs[0], bump.inputs["Height"])
    nt.links.new(bump.outputs["Normal"], b.inputs["Normal"])
    b.inputs["Sheen Weight"].default_value = .25
    return m


def room(felt, wall, lamp, accent, pieces, crown_on=False):
    """A corner of the room's own table under its lamp, the wall behind it out of focus."""
    # The cloth, then a padded rail with a gold line along the far edge.
    lathe([(0, 0), (4.6, 0), (4.62, -.02)], cloth(felt), (0, 0, 0), n=128)
    ring(4.75, .3, mat(WOOD, rough=.25), (0, 0, .02))
    ring(4.4, .035, gold(), (0, 0, .02))
    # Wall panels and warm lights, far enough back to melt.
    box((30, .3, 14), mat(wall, rough=.6), (0, 11, 4), bevel=0)
    for i in range(-3, 4):
        box((.14, .2, 9), gold(), (i * 2.2, 10.7, 4), bevel=0)
    rnd = random.Random(4)
    for i in range(26):
        c = lamp if i % 3 else accent
        ball(rnd.uniform(.06, .14), mat(c, glow=rnd.uniform(9, 22)), (rnd.uniform(-5.4, 5.4), rnd.uniform(7.5, 10), rnd.uniform(1.4, 6.8)))
    light((0, .6, 6.5), (0, -.4, 0), 1.6, 620, lamp)
    light((-4, -5, 4), (0, 0, .5), 2.5, 190, (1, .93, .85))
    light((5, 1, 3), (0, 0, .6), 1.5, 240, accent)
    pieces()
    camera((0, -9.2, 3.5), (0, 0, 1.12), lens=78, focus=(0, -.6, .8), fstop=.55)


def lean(rank, suit, x, y, turn, w=1.35, back=16):
    h = w * 1.44
    playing_card(rank, suit, (x, y, h / 2 * math.cos(math.radians(back))), (math.radians(-back), 0, math.radians(turn)), w)


def room_bronze():
    def pieces():
        lean("A", "S", -.52, .1, 10)
        lean("9", "H", .62, .35, -8)
        stack([GREEN] * 4, -1.25, -1.0, r=.48, seed=1)
        stack([ORANGE] * 3, 1.3, -.8, r=.48, seed=2)
        chip(GREEN, (.15, -1.35, .07), (0, 0, .3), r=.48, h=.13)
    room((.01, .17, .085), (.05, .025, .012), (1, .72, .4), (1, .5, .2), pieces)


def room_silver():
    def pieces():
        lean("K", "S", -.55, .1, 10)
        lean("A", "D", .6, .35, -8)
        stack([STEEL] * 6, -1.3, -.8, r=.48, seed=3)
        stack([BLUE] * 5, 1.3, -.75, r=.48, seed=4)
        stack([BLACK] * 2, .1, -1.35, r=.48, seed=5)
    room((.012, .07, .24), (.02, .03, .07), (.86, .92, 1), (.35, .6, 1), pieces)


def room_vip():
    def pieces():
        lean("A", "H", -.55, .1, 10)
        lean("K", "D", .6, .35, -8)
        stack([GOLD] * 9, -1.35, -.65, r=.48, seed=6)
        stack([BLACK] * 7, 1.35, -.6, r=.48, seed=7)
        stack([PURPLE] * 4, -.55, -1.3, r=.48, seed=8)
        stack([GOLD] * 3, .6, -1.35, r=.48, seed=9)
    room((.23, .012, .035), (.07, .01, .015), (1, .75, .42), (1, .35, .3), pieces)


def room_trio():
    def pieces():
        lean("7", "S", -1.0, .3, 14, 1.2)
        lean("7", "D", 0, .05, 0, 1.2)
        lean("7", "C", 1.0, .3, -14, 1.2)
        for i, c in enumerate((RED, GOLD, BLUE)):
            stack([c] * 3, -1.15 + 1.15 * i, -1.2, r=.44, seed=20 + i)
    room((.0, .17, .1), (.02, .045, .04), (1, .8, .5), (.2, .9, .6), pieces)


def room_headsup():
    def pieces():
        lean("J", "S", -.95, .15, 24, 1.35)
        lean("Q", "H", .95, .15, -24, 1.35)
        chip(RED, (0, -.75, .52), (math.radians(80), 0, 0), r=.52, h=.15)
        stack([PURPLE] * 4, -1.3, -1.15, r=.45, seed=30)
        stack([PURPLE] * 4, 1.3, -1.15, r=.45, seed=31)
    room((.015, .05, .22), (.03, .015, .07), (.95, .86, 1), (.75, .35, 1), pieces)


# The newer rooms and the events: (cloth, wall, lamp, accent, pieces). Cloths follow Theme.ClothOf.
PLUM, ONYX, TEAL, ROYAL = (.085, .015, .17), (.032, .026, .022), (.005, .085, .11), (.022, .032, .24)
FELT, NAVY, WINE = (.01, .17, .085), (.012, .07, .24), (.23, .012, .035)


def room_duo():
    def pieces():
        lean("Q", "C", -.52, .1, 10)
        lean("8", "D", .62, .35, -8)
        stack([ORANGE] * 3, -1.25, -1.0, r=.48, seed=40)
        stack([GREEN] * 3, 1.25, -1.0, r=.48, seed=41)
    room(FELT, (.05, .025, .012), (1, .72, .4), (1, .5, .2), pieces)


def room_club():
    def pieces():
        lean("K", "C", -.55, .1, 10)
        lean("Q", "H", .6, .35, -8)
        stack([PURPLE] * 6, -1.3, -.8, r=.48, seed=42)
        stack([RED] * 5, 1.3, -.75, r=.48, seed=43)
        stack([PURPLE] * 2, .1, -1.35, r=.48, seed=44)
    room(PLUM, (.05, .012, .08), (1, .7, .95), (1, .15, .75), pieces)


def room_gold():
    def pieces():
        lean("A", "D", -.55, .1, 10)
        lean("K", "S", .6, .35, -8)
        stack([GOLD] * 8, -1.35, -.65, r=.48, seed=45)
        stack([GOLD] * 6, 1.35, -.65, r=.48, seed=46)
        stack([BLACK] * 4, -.45, -1.3, r=.48, seed=47)
        chip(GOLD, (.6, -1.4, .07), (0, 0, .4), r=.48, h=.13, golden=True)
    room(ONYX, (.06, .035, .01), (1, .76, .38), (1, .66, .2), pieces)


def room_diamond():
    def pieces():
        lean("A", "D", -1.0, .3, 14, 1.2)
        lean("K", "D", 0, .05, 0, 1.2)
        lean("Q", "D", 1.0, .3, -14, 1.2)
        stack([STEEL] * 7, -1.3, -1.0, r=.46, seed=48)
        stack([CREAM] * 4, 0, -1.35, r=.46, seed=49)
        stack([STEEL] * 7, 1.3, -1.0, r=.46, seed=50)
    room(TEAL, (.01, .04, .055), (.82, .96, 1), (.25, .85, 1), pieces)


def room_penthouse():
    def pieces():
        lean("A", "S", -.55, .1, 10)
        lean("A", "H", .6, .35, -8)
        stack([CREAM] * 9, -1.4, -.6, r=.46, seed=51)
        stack([GOLD] * 10, 1.4, -.6, r=.46, seed=52)
        stack([BLACK] * 6, -.55, -1.3, r=.46, seed=53)
        stack([GOLD] * 4, .55, -1.35, r=.46, seed=54)
    room(ROYAL, (.012, .015, .06), (.9, .9, 1), (.4, .5, 1), pieces)


def room_highhand():
    def pieces():
        # One hand up on top of everybody's chips: it takes the lot.
        lean("K", "H", -.5, .1, 10)
        lean("Q", "S", .55, .35, -8)
        for i, c in enumerate((RED, GOLD, GREEN, BLUE, PURPLE)):
            stack([c] * (4 + (i * 2) % 5), -1.4 + .7 * i, -.85 - .35 * (i % 2), r=.42, seed=60 + i)
    room((.23, .012, .035), (.07, .01, .015), (1, .78, .45), (1, .45, .2), pieces)


def room_showdown():
    def pieces():
        lean("A", "C", -.55, .1, 10)
        lean("Q", "D", .6, .35, -8)
        for i, c in enumerate((GOLD, BLACK, RED)):
            stack([c] * (9 - 2 * i), -1.2 + 1.2 * i, -.95, r=.48, seed=66 + i)
    room(TEAL, (.01, .04, .055), (1, .85, .6), (.95, .6, .3), pieces)


def room_sprint():
    def pieces():
        # Five chips on edge, rolling: five quick hands.
        lean("5", "H", 0, .3, 0, 1.45)
        for i, c in enumerate((RED, ORANGE, GOLD, GREEN, BLUE)):
            chip(c, (-1.5 + .75 * i, -1.1 + .12 * abs(i - 2), .42), (math.radians(82), 0, math.radians(28)), r=.42, h=.13)
    room(TEAL, (.01, .04, .055), (1, .9, .7), (.2, .9, .9), pieces)


def on_felt(build, scale, y, foot):
    """Stands a menu icon on the room's table; `foot` is how far the icon reaches below its own origin."""
    before = set(bpy.data.objects)
    build()
    made = [o for o in bpy.data.objects if o not in before]
    base = bpy.data.objects.new("base", None)
    bpy.context.collection.objects.link(base)
    for o in made:
        o.parent = base
    base.scale = (scale,) * 3
    base.location = (0, y, foot * scale)


def room_tournament():
    def pieces():
        on_felt(trophy, .92, .15, 1.3)
        stack([GOLD] * 4, -1.35, -.8, r=.46, seed=60)
        stack([RED] * 4, 1.35, -.8, r=.46, seed=61)
    room(WINE, (.07, .01, .015), (1, .75, .42), (1, .35, .3), pieces)


def room_grand():
    def pieces():
        on_felt(crown, .95, .1, .8)
        stack([GOLD] * 9, -1.45, -.5, r=.46, seed=62)
        stack([GOLD] * 9, 1.45, -.5, r=.46, seed=63)
        stack([BLUE] * 4, -.6, -1.35, r=.46, seed=64)
        stack([BLUE] * 4, .6, -1.35, r=.46, seed=65)
    room(ROYAL, (.012, .015, .06), (1, .84, .55), (.45, .5, 1), pieces)


def room_duel():
    def pieces():
        lean("K", "S", -.95, .15, 24, 1.35)
        lean("K", "H", .95, .15, -14, 1.35)
        stack([BLUE] * 5, -1.2, -1.15, r=.46, seed=66)
        stack([RED] * 5, 1.2, -1.15, r=.46, seed=67)
    room(PLUM, (.05, .012, .08), (.95, .86, 1), (.75, .35, 1), pieces)


def room_double():
    def pieces():
        lean("6", "S", -.55, .1, 10)
        lean("5", "D", .6, .35, -8)
        stack([GREEN] * 4, -1.0, -1.15, r=.5, seed=68)
        stack([GREEN] * 8, 1.0, -1.15, r=.5, seed=69)
    room(ONYX, (.06, .035, .01), (1, .8, .5), (.3, 1, .5), pieces)


def room_streak():
    def pieces():
        lean("A", "H", 0, .35, 0, 1.45)
        # Five wins in a row, each worth more.
        for i in range(5):
            stack([RED if i < 4 else GOLD] * (i * 2 + 1), -1.6 + .8 * i, -1.0, r=.38, seed=70 + i)
    room(WINE, (.09, .012, .008), (1, .62, .3), (1, .25, .08), pieces)


ICONS = {"gift": gift, "missions": missions, "trophy": trophy, "season": season, "shop": shop, "play": play, "friends": friends,
         "stats": stats, "gear": gear, "lock": lock, "video": video, "medal": medal, "crown": crown, "coin": coin, "envelope": envelope}
ICONS.update({f"pile{d}": (lambda d=d: pile(d)) for d in PILE})
ROOMS = {name: f for name, f in globals().items() if name.startswith("room_")}


def main():
    names = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    os.makedirs(OUT, exist_ok=True)
    for name in names or [*ICONS, *ROOMS]:
        if name in ICONS:
            s = reset(256, 256)
            studio()
            ICONS[name]()
        else:
            s = reset(640, 800, transparent=False, samples=96)
            ROOMS[name]()
        s.render.filepath = os.path.join(OUT, name + ".png")
        bpy.ops.render.render(write_still=True)
        print("RENDERED", name, flush=True)


main()
