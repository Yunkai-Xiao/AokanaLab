"""Fit the CC0 skinned Asuka avatar to the first Coastal Flight roster portrait.

Run with Python, NumPy and Pillow: refine_asuka_face.py input.glb output.glb
Use the shipped Assets/FC/Resources/AsukaRig.glb as input. The accompanying
AsukaFaceSource.zip preserves only the original face geometry, morph coordinates,
colour textures and material factors for repeatable fitting without a duplicate rig.
"""
import argparse
import hashlib
import io
import json
import struct
from pathlib import Path
from zipfile import ZipFile

import numpy as np
from PIL import Image, ImageFilter

FIT = "roster-portrait-v1"


def face_fit(points, iris):
    x, y, z = points.T
    side = np.abs(x)
    sign = np.sign(x)
    front = np.clip((.025 - z) / .035, 0, 1)
    fitted = points.copy()

    # Narrow the transition below the cheekbones and carry the chin slightly lower.
    jaw = np.exp(-((y - 1.417) / .038) ** 2) * front
    fitted[:, 0] -= x * (.145 * jaw)
    fitted[:, 1] -= .0048 * np.clip((1.444 - y) / .058, 0, 1) * front
    nose = np.exp(-(x / .018) ** 2 - ((y - 1.451) / .019) ** 2)
    fitted[:, 2] += .0028 * nose * front
    cheek = np.exp(-((side - .052) / .021) ** 2 - ((y - 1.449) / .018) ** 2)
    fitted[:, 2] -= .0018 * cheek * front

    # Shared continuous warp on the aperture, eye whites, lids, brows and skin.
    # Re-evaluate it on every expression pose below to keep blinking registered.
    region = np.exp(-((y - 1.477) / .044) ** 4 - ((side - .046) / .048) ** 4) * front
    lateral = np.clip((side - .042) / .030, -1.10, 1.28)
    fitted[:, 0] += sign * region * (.0015 + .0048 * lateral)
    ramp = np.where(iris, .16, 1.0) * lateral
    fitted[:, 1] += region * (.0049 * ramp + .12 * (y - 1.477))
    fitted[:, 0] -= sign * np.where(iris, (side - .042) * .12, 0)
    # Angle the brows toward the bridge along the portrait's upper lid line.
    brows = np.exp(-((y - 1.514) / .015) ** 2) * front
    fitted[:, 1] += brows * np.clip((side - .046) * .055, -.0032, .0024)
    lips = np.exp(-(x / .035) ** 4 - ((y - 1.420) / .022) ** 4) * front
    fitted[:, 0] += .105 * lips * x
    return fitted


def irises(image, highlights):
    a = np.asarray(image).copy()
    h, w = a.shape[:2]
    y, x = np.mgrid[:h, :w]
    x = ((x + .5) / w % .5 - .25) / .113
    y = ((y + .5) / h - .5) / .253
    r = np.hypot(x, y)
    if highlights:
        glint = np.zeros_like(r)
        for cx, cy, rx, ry, strength in [
            (-.62, .06, .145, .088, 1), (.44, -.51, .065, .052, .96), (.56, .47, .070, .030, .83)
        ]:
            q = np.hypot((x - cx) / rx, (y - cy) / ry)
            glint = np.maximum(glint, np.clip((1.05 - q) / .20, 0, 1) * strength)
        a[:, :, :3] = [250, 251, 255]
        a[:, :, 3] = np.uint8(glint * 255)
    else:
        # Indigo upper crescent, small vertically elongated pupil, pale blue lower facet.
        stops = [-1.1, -.55, -.22, .18, .56, .85, 1.15]
        swatches = np.array([[28,31,68],[40,48,99],[47,61,126],[54,92,163],
                             [84,147,207],[133,204,233],[159,219,238]])
        rgb = np.stack([np.interp(y, stops, swatches[:, k]) for k in range(3)], axis=-1)
        shafts = (np.sin(np.arctan2(x, y) * 17) + .5 * np.cos(np.arctan2(x, y) * 26))
        rgb += shafts[:, :, None] * np.clip((y + .16) * 1.8, 0, 1)[:, :, None] * [2.5,3.5,4.]
        pupil = np.hypot(x / .213, (y + .048) / .35)
        dim = np.clip((1.12 - pupil) / .33, 0, 1)[:, :, None]
        rgb = rgb * (1 - dim) + np.array([39,51,99]) * dim
        rim = np.clip((r - .80) / .22, 0, 1)[:, :, None]
        rgb = rgb * (1 - .80 * rim) + np.array([28,37,71]) * (.80 * rim)
        a[:, :, :3] = np.uint8(np.clip(rgb, 0, 255))
    return Image.fromarray(a)


def paint(image, material):
    if material in (5, 6):
        return irises(image, material == 6)
    a = np.array(image)
    rgb = a[:, :, :3].astype(float)
    h, w = a.shape[:2]
    v, u = np.mgrid[:h, :w]
    v, u = (v + .5) / h, (u + .5) / w
    if material == 0:
        # Oral lining and tongue keep separate depth and softly painted planes.
        cavity = v > .495
        tongue = (u > .495) & ~cavity
        light = np.clip((rgb @ [.36, .51, .13] - 18) / 138, 0, 1)
        for mask, dark, bright in [
            (cavity, [139,62,71], [227,144,148]),
            (tongue, [193,104,117], [250,169,164]),
        ]:
            rgb[mask] = np.array(dark) + light[mask, None] * (np.array(bright) - dark)
    elif material == 2:
        # Thin the painted lash band itself, then taper the inner third into the
        # corner without shifting the rim of the underlying eyelid geometry.
        narrow = np.asarray(image.getchannel('A').filter(ImageFilter.MinFilter(9))).astype(float)
        old = a[:, :, 3].astype(float)
        toward_nose = np.clip((.35 - np.abs(u - .5)) / .24, 0, 1)
        a[:, :, 3] = np.uint8((.75 * narrow + .25 * old) * (1 - .27 * toward_nose))
    elif material == 3:
        # Retain the authored lash tips without the dense feathered extensions.
        a[:, :, 3] = np.uint8(a[:, :, 3] * .40)
    elif material == 7:
        nose = np.exp(-((u - .5) / .016) ** 2 - ((v - .675) / .033) ** 2)
        mouth = np.exp(-((u - .5) / .072) ** 4 - ((v - .756) / .015) ** 2)
        cheeks = np.exp(-((np.abs(u - .5) - .200) / .09) ** 2 - ((v - .649) / .049) ** 2)
        rgb = rgb * (1 - .40 * nose[:, :, None]) + np.array([246,207,188]) * .40 * nose[:, :, None]
        # Neutralize the base model's strong orange lipstick at the corners.
        rgb = rgb * (1 - .46 * mouth[:, :, None]) + np.array([229,175,165]) * .46 * mouth[:, :, None]
        rgb += cheeks[:, :, None] * [3,-3,3]
    a[:, :, :3] = np.uint8(np.clip(rgb, 0, 255))
    return Image.fromarray(a)


def modify(source, destination):
    raw = source.read_bytes()
    if raw[:4] != b'glTF':
        raise ValueError("Expected binary glTF")
    jlen = struct.unpack_from('<I', raw, 12)[0]
    g = json.loads(raw[20:20+jlen])
    blob = raw[28+jlen:]
    asset = g['asset'].setdefault('extras', {})
    asset['asukaFaceFit'] = FIT
    views = g['bufferViews']
    blocks = [bytearray(blob[v.get('byteOffset', 0):v.get('byteOffset', 0)+v['byteLength']]) for v in views]

    # Restore editable input only where the fitting pass writes. This also allows a
    # later artist to rebake the shipped mesh while retaining unrelated suit edits.
    mesh = next(m for m in g['meshes'] if m['name']=='Face.baked')
    with ZipFile(Path(__file__).with_name('AsukaFaceSource.zip')) as baseline:
        source_info = json.loads(baseline.read('source.json'))
        indices = [g['accessors'][part['indices']]['bufferView'] for part in mesh['primitives']]
        signature = hashlib.sha256(b''.join(blocks[i] for i in indices)).hexdigest()
        if signature != source_info['faceIndexHash']:
            raise ValueError("Face topology does not match the Asuka source mesh.")
        for index in source_info['views']:
            blocks[index] = bytearray(baseline.read(f'views/{index}.bin'))
        for index, color in source_info['baseColorFactors'].items():
            g['materials'][int(index)]['pbrMetallicRoughness']['baseColorFactor'] = color

    def array(index):
        accessor = g['accessors'][index]
        view_id = accessor['bufferView']
        dtype = np.dtype({5123:'<u2',5125:'<u4',5126:'<f4'}[accessor['componentType']])
        width = {'SCALAR':1,'VEC2':2,'VEC3':3}[accessor['type']]
        return np.ndarray((accessor['count'],width),dtype,blocks[view_id],
                          offset=accessor.get('byteOffset',0),
                          strides=(views[view_id].get('byteStride',width*dtype.itemsize),dtype.itemsize))

    def write(index, values):
        array(index)[:] = values
        if not np.isfinite(values).all():
            raise ValueError("Invalid face position or expression")
        a = g['accessors'][index]
        a.update(min=values.min(axis=0).tolist(), max=values.max(axis=0).tolist())

    parts = mesh['primitives']
    first = parts[0]
    assert all(p['attributes']['POSITION']==first['attributes']['POSITION'] and p['targets']==first['targets'] for p in parts)
    idx = first['attributes']['POSITION']
    original = array(idx).copy()
    iris = np.zeros(len(original), dtype=bool)
    for p in parts:
        if p['material'] in (5,6):
            iris[array(p['indices']).ravel()] = True
    fitted = face_fit(original, iris)
    write(idx, fitted)
    uv = array(first['attributes']['TEXCOORD_0'])
    inside = np.zeros(len(original),dtype=bool)
    inside[array(first['indices']).ravel()] = True
    teeth = inside & (uv[:,0] < .49) & (uv[:,1] < .49)
    for name, target in zip(mesh['extras']['targetNames'], first['targets'], strict=True):
        key = target['POSITION']
        morph = array(key).copy()
        posed = original + morph
        result = face_fit(posed, iris) - fitted
        if name.endswith(('_MTH_A','_MTH_Joy')):
            x,y,z = posed.T
            lip = np.exp(-(x/.035)**4 - ((y-1.419)/.028)**4) * np.clip((-z-.035)/.027,0,1)
            lower = np.clip((1.422-y)/.015,0,1)
            corners = np.clip(np.abs(x)/.022,0,1)**1.6
            result[:,0] += .22 * x * lip
            result[:,1] += lip * (.0045 * corners - .0065 * lower * (1-.65*corners))
            # Let the tongue sit in front of the teeth on a full, open smile.
            result[teeth,2] += np.float32(.009)
        write(key,result)

    for mat_id in [0,2,3,5,6,7]:
        m = g['materials'][mat_id]['pbrMetallicRoughness']
        tid = m['baseColorTexture']['index']
        image = g['images'][g['textures'][tid]['source']]
        vid = image['bufferView']
        im = Image.open(io.BytesIO(blocks[vid])).convert('RGBA')
        out = io.BytesIO()
        paint(im, mat_id).save(out, format='PNG', optimize=True)
        blocks[vid] = out.getvalue()
        image['mimeType'] = 'image/png'
    for i,col in [(2,[.21,.083,.091,1]),(3,[.18,.080,.091,1]),(4,[.47,.19,.20,1])]:
        g['materials'][i]['pbrMetallicRoughness']['baseColorFactor'] = col

    result = bytearray()
    for v,block in zip(views, blocks, strict=True):
        result.extend(bytes(-len(result)%4))
        v.update(byteOffset=len(result),byteLength=len(block))
        result.extend(block)
    result.extend(bytes(-len(result)%4))
    g['buffers'][0]['byteLength'] = len(result)
    metadata = json.dumps(g,ensure_ascii=False,separators=(',',':')).encode()
    metadata += b' ' * (-len(metadata)%4)
    out = struct.pack('<4sIIII',b'glTF',2,28+len(metadata)+len(result),len(metadata),0x4e4f534a)
    destination.write_bytes(out+metadata+struct.pack('<II',len(result),0x004e4942)+result)


if __name__ == '__main__':
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument('source',type=Path)
    cli.add_argument('destination',type=Path)
    args = cli.parse_args()
    modify(args.source,args.destination)

