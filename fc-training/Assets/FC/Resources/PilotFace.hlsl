// Landmark registration in the four straight-on face paintings; atlas origin is top left.
float3 pilotNeck(float3 p, float sun)
{
    // One warm cast shadow under the jaw, tapering off towards the collar.
    float cast = smoothstep(.276,.321, p.y);
    return lerp(float3(.985,.891,.842), float3(.89,.713,.693),
        .28 * (1.0-smoothstep(-.35,.5,sun)) + .61 * cast);
}

float2 pilotFaceUV(float3 p, int index)
{
    float2 eyeL, eyeR, mouth;
    if (index == 0) { eyeL = float2(187,296); eyeR = float2(459,292); mouth = float2(319,499); }
    else if (index == 1) { eyeL = float2(799,291); eyeR = float2(1080,291); mouth = float2(943,502); }
    else if (index == 2) { eyeL = float2(182,925); eyeR = float2(458,922); mouth = float2(324,1120); }
    else { eyeL = float2(804,924); eyeR = float2(1089,917); mouth = float2(949,1118); }
    float2 eyes = (eyeL + eyeR) * .5;
    if (index == 0)
    {
        // Register the paint to Asuka's ocular cups and the centre of her parted lips.
        float eyeY = .436 - p.y;
        float orbit = exp(-eyeY*eyeY/.0016);
        float eyeToMouth = eyeY / (.082 + .008*orbit);
        float2 portrait = eyes + (eyeL-eyeR) * (p.x / (.106+.014*orbit)) + (mouth-eyes) * eyeToMouth;
        float lip = 1.0-smoothstep(.016,.039,abs(eyeY-.082));
        portrait = lerp(portrait,mouth+(portrait-mouth)*float2(.87,.77),lip);
        return clamp(portrait,float2(2.0,96.0),float2(625.0,625.0)) / 1254.0;
    }
    float eyeY = .439 - p.y;
    float aperture = index == 1 ? .005 : index == 2 ? .025 : index == 3 ? .010 : .018;
    float eyeHeight = .081 + aperture * exp(-eyeY * eyeY / .0011);
    float2 uv = eyes + (eyeL - eyeR) * (p.x / .128) + (mouth - eyes) * (eyeY / eyeHeight);
    float2 cell = float2(eyeL.x > 627 ? 627 : 0, eyeL.y > 627 ? 627 : 0);
    return clamp(uv, cell + float2(2.0,96.0), cell + 625.0) / 1254.0;
}

// The small open smile above Asuka's unused forehead compresses as the lips begin to part.
float3 pilotMouthSample(float2 uv, int index, float reach)
{
    float2 delta = uv * 1254.0 - float2(319.0,499.0);
    float2 extent = float2(.84 + .10 * reach, .10 + .64 * reach);
    float2 source = clamp(delta / extent, float2(-72,-42), float2(72,42));
    float blend = index == 0 ? smoothstep(.05,.40,reach) : 0.0;
    blend *= (1.0 - smoothstep(55.0,67.0,abs(delta.x))) * (1.0 - smoothstep(23.0,31.0,abs(delta.y)));
    return float3((float2(314.0,47.0) + source) / 1254.0, blend);
}

float pilotBlink(float phase, int index)
{
    // Thirty periods divide FlightPose.Phase's wrap.
    float cycle = 20.94395;
    float shifted = phase + 5.7 + 3.6 * float(index);
    float t = shifted - cycle * floor(shifted / cycle);
    return smoothstep(18.50,18.95,t) * (1.0 - smoothstep(19.08,19.96,t));
}

float3 eyelidPaint(float3 paint, float2 uv, int index, float blink)
{
    if (blink <= 0.0) return paint;
    float2 origin = float2(index == 1 || index == 3 ? 627.0 : 0.0,index >= 2 ? 627.0 : 0.0);
    float2 p = uv * 1254.0 - origin;
    bool mirrored = p.x > 313.5;
    float2 iris;
    if (index == 0) iris = mirrored ? float2(459,292) : float2(187,296);
    else if (index == 1) iris = mirrored ? float2(453,291) : float2(172,291);
    else if (index == 2) iris = mirrored ? float2(458,295) : float2(182,298);
    else iris = mirrored ? float2(462,290) : float2(177,297);
    float x = (p.x - iris.x) * (mirrored ? -1.0 : 1.0);
    float y = p.y - iris.y;
    float u = (x + 130.0) / 198.0;
    float a = clamp(u,0.0,1.0);
    float arc = 4.0 * a * (1.0-a);
    float corner = lerp(-28.0,-3.0,a);
    float upper = corner - 40.0 * arc;
    float edge = lerp(upper,corner + 34.0 * arc,blink);
    float extent = smoothstep(-.12,-.01,u) * (1.0-smoothstep(1.00,1.10,u));
    extent *= smoothstep(upper-28.0,upper-12.0,y) * (1.0-smoothstep(51.0,65.0,y));
    float cover = lerp(1.0-smoothstep(edge-1.0,edge+1.0,y),1.0,smoothstep(.72,.99,blink));
    float stroke = 1.0-smoothstep(1.3,3.5,abs(y-edge)/(.45+arc*.63));
    stroke *= smoothstep(-.012,.045,u) * (1.0-smoothstep(.91,1.0,u));
    float3 lid = lerp(float3(.984,.900,.872),float3(.954,.827,.807),
        (1.0-smoothstep(0.0,22.0,abs(edge-y))) * .45);
    float weight = extent * smoothstep(.0,.22,blink);
    paint = lerp(paint,lid,weight*cover);
    return lerp(paint,float3(.30,.16,.19),weight*stroke);
}

float3 asukaSkin(float3 paint, float3 p, float3 normal, float sun, float facing, float fringeShadow)
{
    float3 local = p - float3(0.0,.421,.455);
    float x = abs(local.x), y = local.y;
    float front = smoothstep(.026,.069,local.z);
    float paintMask = front * (1.0-smoothstep(.105,.127,x)) *
        smoothstep(-.129,-.099,y) * (1.0-smoothstep(.081,.120,y));
    float3 skin = lerp(float3(.989,.887,.823),paint,paintMask);
    float2 eye = float2((x-.060)/.043,(y-.015)/.024);
    float feature = 1.0-smoothstep(.82,1.65,dot(eye,eye));
    float mandible = smoothstep(.22,.88,-normal.y) * (1.0-smoothstep(-.105,-.060,y));
    float side = smoothstep(.039,.110,x);
    float unlit = 1.0-smoothstep(-.32,.52,sun);
    // A soft cheek halftone gives way to a narrow, warmer cel shade under the jaw.
    float shade = (.045+.40*side)*unlit + .14*mandible;
    float2 nose = float2((x-.013)/.011,(y+.038)/.009);
    float noseWing = exp(-dot(nose,nose));
    shade += noseWing*.14*(1.0-smoothstep(.00,.56,sun));
    shade *= 1.0-.76*feature;
    skin *= lerp(float3(1.0,1.0,1.0),float3(.93,.77,.75),clamp(shade,0.0,1.0));
    skin *= lerp(float3(1.0,1.0,1.0),float3(.96,.83,.82),fringeShadow*(1.0-.80*feature));
    float edge = (1.0-smoothstep(.012,.16,abs(facing))) *
        max(smoothstep(.065,.099,x),1.0-smoothstep(-.101,-.062,y));
    return skin * lerp(float3(1.0,1.0,1.0),float3(.72,.51,.49),edge*.70);
}

float3 pilotSkin(float3 base, float3 paint, float3 p, float3 normal, float sun, float facing, float blink, float fringeShadow, int index)
{
    if (index == 0) return asukaSkin(paint,p,normal,sun,facing,fringeShadow);
    float y = p.y - .421;
    float mask = (1.0 - smoothstep(.110,.138,abs(p.x))) * smoothstep(.027,.074,p.z-.455)
        * smoothstep(-.139,-.104,y) * (1.0 - smoothstep(.080,.128,y));
    float jaw = (1.0 - smoothstep(-.84,-.15,normal.y)) * (1.0-smoothstep(-.09,.005,y));
    // Keep the centre of the face softly lit, with cel shadow along the temple
    // and underneath the jaw instead of a broad round shadow at the nasal tip.
    float sidePlane = smoothstep(.051,.116,abs(p.x));
    float shade = (1.0 - smoothstep(-.32,.40,sun)) * (.11 + .63 * sidePlane) + jaw * .19;
    float3 skin = lerp(lerp(base, float3(.989,.910,.877), .82), paint, mask);
    float2 eye = float2((abs(p.x)-.064)/.031, (p.y-.439)/.027);
    skin *= lerp(float3(1.0,1.0,1.0), float3(.969,.886,.871),
        fringeShadow * smoothstep(.78,1.46,dot(eye,eye)));
    float2 pupil = float2((abs(p.x) - .064) / .0065, (p.y - .439) / .012);
    skin *= 1.0 - .34 * exp(-dot(pupil,pupil)) * mask * (1.0 - smoothstep(.20,.72,blink));
    float jawEdge = max(smoothstep(.066,.102,abs(p.x)), 1.0-smoothstep(-.105,-.073,y));
    float contour = (1.0 - smoothstep(.02,.19,abs(facing))) * jawEdge * (1.0 - smoothstep(.025,.085,y));
    float3 lit = skin * lerp(float3(1.0,1.0,.995), float3(.94,.84,.85), min(shade,1.0));
    return lerp(lit, lit * float3(.68,.48,.49), contour * .72);
}
