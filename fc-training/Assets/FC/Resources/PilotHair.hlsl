// Register the frontal hair painting independently of the expression UVs. Side and
// rear locks retain their own root-to-tip coordinates during deformation.
float2 crownPaintUV(float3 p, float pilot)
{
    float2 eyeL, eyeR, mouth;
    if (pilot < .5) { eyeL=float2(266,267); eyeR=float2(374,241); mouth=float2(334,331); }
    else if (pilot < 1.5) { eyeL=float2(905,241); eyeR=float2(1011,260); mouth=float2(950,325); }
    else if (pilot < 2.5) { eyeL=float2(265,894); eyeR=float2(374,884); mouth=float2(324,961); }
    else { eyeL=float2(905,876); eyeR=float2(1018,854); mouth=float2(974,940); }
    float2 eyes=(eyeL+eyeR)*.5;
    float2 uv=eyes+(eyeL-eyeR)*(p.x/.122)+(mouth-eyes)*((.439-p.y)/.087);
    float2 cell=float2(eyeL.x>627?627:0,eyeL.y>627?627:0);
    return clamp(uv,cell+2.0,cell+625.0)/1254.0;
}

// UV.y runs root to tip. Distant groups keep a single readable value;
// close up the painted fibres break the ribbon of light across the crown.
float3 pilotHair(float3 baseColor, float3 paint, float2 uv, float sun, float pilot, float3 crown, float3 p)
{
    float value = dot(paint, float3(.26,.54,.20));
    float ink = 1.0 - smoothstep(.42,.63,value);
    float silk = smoothstep(.54,.735,value);
    float3 dye = pilot < .5 ? float3(1.04,.946,.935)
        : pilot < 1.5 ? float3(.94,.90,1.08)
        : pilot < 2.5 ? float3(1.02,.985,1.015) : float3(1.05,.89,1.04);
    float3 glint = pilot < .5 ? float3(1.0,.82,.78)
        : pilot < 1.5 ? float3(.64,.60,.77)
        : pilot < 2.5 ? float3(1.0,.958,.86) : float3(.994,.83,.905);
    float warp = uv.x + .0035*sin(uv.y*18.0 + uv.x*9.0) + .005*cos(uv.y*7.0 + uv.x*12.0);
    float stroke = abs((warp*74.0-floor(warp*74.0)) - .5);
    float fibre = (1.0-smoothstep(.012,.115,stroke)) * (.35+.65*ink);
    float band = abs(uv.y - (.233 + .026*sin(uv.x*26.0) + .021*cos(uv.x*11.0)));
    float glancing = (1.0-smoothstep(.008,.066,band)) * (.35+.65*silk);
    float broad = (1.0-smoothstep(.03,.21,band)) * silk;
    float lit = smoothstep(-.50,.83,sun);
    float3 colour = baseColor * dye * (.88 + .14*lit - .080*ink - .070*fibre);
    float shine = (.13*broad + .51*glancing) * (.5+.5*lit);
    colour = lerp(colour,glint,shine);
    if (pilot < .5)
    {
        // Preserve the pigment changes in the painted silk: raspberry at the
        // underside, peach along the combed highlights, and ink in the folds.
        float3 pigment = paint / float3(.86,.47,.49);
        float strandShade = smoothstep(.39,.62,value);
        float3 undertone = lerp(float3(.77,.61,.74),float3(1.0,.98,.96),lit);
        colour = baseColor * undertone * lerp(float3(1.0,1.0,1.0),pigment,.84);
        colour = lerp(colour*float3(.88,.79,.86),colour,strandShade);
        colour = lerp(colour,glint,shine*.38);
    }
    float match;
    if (pilot < .5) match = smoothstep(.095,.24,crown.r-crown.g) * smoothstep(-.097,-.025,crown.b-crown.g);
    else if (pilot < 1.5) match = (1.0-smoothstep(.50,.70,crown.g)) * smoothstep(.012,.068,crown.b-crown.g);
    else if (pilot < 2.5) match = (1.0-smoothstep(.138,.205,crown.r-crown.g)) * smoothstep(.28,.62,crown.g) * smoothstep(-.01,.06,crown.r-crown.b);
    else match = smoothstep(.08,.22,crown.r-crown.g) * smoothstep(.032,.092,crown.b-crown.g);
    float forehead = smoothstep(.064,.104,p.y-.421) * smoothstep(.024,.088,p.z-.455);
    return lerp(colour, crown*(.91+.09*lit), forehead*match*.92);
}
