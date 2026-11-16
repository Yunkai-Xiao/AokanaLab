// Y is the contact plane's up direction; the scoring triangles point down in that plane.
float triangleEdge(float2 p, float inradius)
{
    return max(p.y, .8660254 * abs(p.x) - .5 * p.y) - inradius;
}

float triangleBand(float edge, float width, float aa)
{
    return 1.0 - smoothstep(width, width + aa, abs(edge));
}

// Thin angular fragments kicked away from the corners on the first flash.
float fieldShard(float2 p, float spread, float aa)
{
    float2 local = p - float2(.62 + .13 * spread, .25 + .12 * spread);
    float edgeDistance = abs(local.y - local.x * .43 - min(0.0, local.x + .004) * 1.25);
    float extent = 1.0 - smoothstep(.08, .14, abs(local.x));
    return extent * (1.0 - smoothstep(.006, .013 + aa, edgeDistance));
}

float4 pointField(float2 uv, float phase, float back, float3 color, float2 poleAxis)
{
    float2 p = 2.0 * uv - 1.0;
    float fade = 1.0 - smoothstep(.64, 1.0, phase);
    if (back < .5)
    {
        // Project the actual vertical pole onto this billboard, including during rolls and overhead passes.
        float s = clamp(dot(p, poleAxis) / max(.0001, dot(poleAxis, poleAxis)), -1.0, 1.0);
        float distanceToPost = length(p - s * poleAxis);
        float core = 1.0 - smoothstep(.115, .145, distanceToPost);
        float bloom = exp(-11.0 * max(0.0, distanceToPost - .13));
        float poleLength = length(poleAxis);
        float fittings = smoothstep(.045,.10,abs(s)) * (1.0 - smoothstep(.81,.87,abs(s)));
        core *= lerp(1.0, fittings, smoothstep(.12,.33,poleLength));
        // Two bright bands run from the contact stripe to the caps as the pilot recoils.
        float wave = exp(-9.0 * abs(abs(s) - 2.15 * phase)) * bloom;
        float2 lengthwise = poleLength > .01 ? poleAxis / poleLength : float2(0, 1);
        float across = abs(dot(p, float2(lengthwise.y, -lengthwise.x)));
        float along = abs(dot(p, lengthwise));
        float spread = smoothstep(0.0, .39, phase);
        float jet = exp(-45.0 * abs(along - .32 * across))
                  * (1.0 - smoothstep(.06, .25, abs(across - (.17 + .55 * spread))))
                  * (1.0 - smoothstep(.2, .55, phase));
        float3 gold = float3(1.0,.78,.18);
        float3 glowTint = lerp(gold, color, .38 * jet);
        float peak = min(1.0, .25 * core + .85 * wave + .75 * jet);
        return float4(lerp(glowTint, float3(1.0,.99,.88), peak),
            fade * min(1.0, .64 * core + .23 * bloom + .83 * wave + .9 * jet));
    }

    float spread = smoothstep(0.0, .19, phase);
    float size = .28 + .18 * spread;
    float edge = triangleEdge(p, size);
    float aa = clamp(fwidth(edge), .003, .02);
    // Three hollow, progressively fainter fields blossom outwards from the touched pilot.
    float outer = triangleBand(edge, .017, aa);
    float middle = triangleBand(triangleEdge(p, size * .72), .013, aa);
    float inner = triangleBand(triangleEdge(p, size * .46), .010, aa);
    float bands = max(outer, max(middle * .91, inner * .78));
    float glow = exp(-42.0 * min(abs(edge), min(abs(triangleEdge(p,size*.72)), abs(triangleEdge(p,size*.46)))));
    float2 turn = float2(-.5*p.x - .8660254*p.y, .8660254*p.x - .5*p.y);
    float2 other = float2(-.5*p.x + .8660254*p.y, -.8660254*p.x - .5*p.y);
    float sparks = max(fieldShard(p,spread,aa), max(fieldShard(turn,spread,aa), fieldShard(other,spread,aa)));
    sparks *= 1.0 - smoothstep(.15,.41,phase);
    float flash = exp(-dot(p,p)*27.0 - phase*39.0);
    float alpha = min(1.0, max(bands, sparks * .72) + .68 * glow + flash) * fade;
    return float4(lerp(color, float3(1.0,.98,1.0), max(.53 * bands, flash)), alpha);
}
