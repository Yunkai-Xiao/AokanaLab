// Shared pixel shading for Unity URP and the Windows OpenGL client.
// Palette values are authored in sRGB; each adapter handles its target color space.
float coastHash(float2 p)
{
    float3 h = frac(float3(p.x, p.y, p.x) * 0.1031);
    h += dot(h, h.yzx + 33.33);
    return frac((h.x + h.y) * h.z);
}

float coastNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(coastHash(i), coastHash(i + float2(1, 0)), u.x),
                lerp(coastHash(i + float2(0, 1)), coastHash(i + float2(1, 1)), u.x), u.y);
}

float coastBrush(float2 p)
{
    return 0.56 * coastNoise(p) + 0.28 * coastNoise(p * 2.17 + 25.1) + 0.16 * coastNoise(p * 4.63 - 19.4);
}

float3 coastSky(float3 direction, float seconds)
{
    float3 d = normalize(direction);
    float azimuth = COAST_ATAN(d.x, d.z) / 6.2831853;
    azimuth += 0.082 * sin(azimuth * 6.2831853);
    float altitude = asin(clamp(d.y, -1.0, 1.0)) / 3.141593;
    float2 uv = float2(frac(0.381 + azimuth + seconds * 0.000075), clamp(0.571 - altitude * 1.55, 0.003, 0.995));
    float3 sky = SampleCoastalSky(uv);
    // Feather the photographed/painted panorama join over a few degrees.
    float edge = smoothstep(0.965, 1.0, uv.x);
    sky = lerp(sky, SampleCoastalSky(float2(0.032 * (1.0 - edge), uv.y)), edge);
    float high = smoothstep(0.78, 0.96, d.y);
    return lerp(sky, float3(0.075, 0.29, 0.65), high * 0.77);
}

// The spectrum texture stores derivatives of a periodic directional wave height field.
// Layers travel at different speeds, as small capillary waves move under the longer swell.
float3 windWaves(float2 p, float seconds)
{
    float2 uv = p / 38.0 + float2(.006,.028) * seconds;
    float3 longWave = SampleWaves(uv);
    float2 rotated = float2(.916*p.x - .402*p.y, .402*p.x + .916*p.y);
    float3 shortWave = SampleWaves(rotated / 8.7 + float2(-.009,.057) * seconds);
    float2 shortSlope = float2(.916*shortWave.x + .402*shortWave.y, -.402*shortWave.x + .916*shortWave.y);
    return float3(longWave.xy*.205 + shortSlope*.105, longWave.z*.73 + shortWave.z*.27);
}

float3 reflectedCoast(float3 world, float3 ray, float3 sky)
{
    // Test progressively wider distances. Mip zero retains the true silhouette at this low map resolution.
    float3 tint = sky;
    float bank = 0.0;
    if (ray.y < .52)
    {
        float travel = 9.0;
        for (int i = 0; i < 17; i++)
        {
            float3 probe = world + ray * travel;
            float4 land = SampleReflectionTerrain(probe.xz);
            float occlusion = smoothstep(.4, 3.8 + travel*.02, land.a*255.0 - max(.4,probe.y));
            if (occlusion > bank)
            {
                float aerial = smoothstep(160.0,2700.0,travel);
                float3 terrain = lerp(land.rgb * float3(.76,.81,.83), float3(.37,.52,.59), aerial*.74);
                tint = lerp(sky,terrain,.78*occlusion);
                bank = occlusion;
            }
            if (bank > .98) break;
            travel = travel * 1.36 + 5.0;
        }
    }
    return tint;
}

float sandBed(float2 p)
{
    return dot(SampleSand(p / 14.6),float3(.299,.587,.114));
}

float3 coastOcean(float3 world, float3 eye, float offshore, float seconds)
{
    float2 p = world.xz;
    float3 view = normalize(eye - world);
    float3 swell = coastSwell(p, seconds);
    float3 wind = windWaves(p,seconds);
    float banks = coastNoise(p * .012 + float2(3.1,8.7));
    float footprint = max(COAST_FWIDTH(p.x),COAST_FWIDTH(p.y));
    float resolved = 1.0-smoothstep(.25,1.5,footprint);
    float2 slope = swell.yz * (1.0-smoothstep(1.5,12.0,footprint))
                 + wind.xy * (.15+.85*resolved) * lerp(.24,1.0,smoothstep(-1.0,34.0,offshore)) * (.86+.30*banks);
    float3 normal = normalize(float3(-slope.x,1.0,-slope.y));
    float3 ray = reflect(-view,normal);
    ray.y = max(.003,ray.y);
    float3 sky = coastSky(ray,seconds);
    float3 reflection = reflectedCoast(world,ray,sky);
    reflection = lerp(reflection,float3(.57,.74,.82),.82*smoothstep(1.4,13.0,footprint));
    float ndv = saturate(dot(view,normal));
    float fresnel = .0204 + .9796 * pow(1.0-ndv,5.0);
    // Beer-Lambert extinction gives the seabed a long pale aqua shelf and a cool blue drop-off.
    float depth = max(0.01,offshore*(.054 + .032*banks) + (banks-.5)*1.45);
    float path = depth / max(.67,sqrt(1.0-(1.0-ndv*ndv)*.5625));
    float3 transmission = exp(-path*float3(.46,.155,.097));
    float3 bottom = float3(.73,.84,.74);
    if (depth < 10.0)
    {
        float2 bottomP = p + slope * min(depth,4.0) + .18*swell.x;
        float scanned = sandBed(bottomP)*1.05 + .15;
        float channel = coastBrush(bottomP*.074);
        bottom = lerp(float3(.48,.65,.51),float3(.86,.90,.75), smoothstep(.20,.80,channel)) * scanned;
        float2 uv = bottomP * .064 + slope*.048;
        float2 warp = SampleWaves(uv*.82 + float2(.009,.011)*seconds).xy;
        float3 folds = SampleWaves(uv + warp*.03 + float2(.017,-.008)*seconds);
        float caustic = pow(saturate(1.0-abs(folds.y+folds.x*.32)*3.4),5.0);
        bottom += float3(.09,.12,.072) * caustic * smoothstep(.04,.75,depth) * (1.0-smoothstep(2.0,8.0,depth));
    }
    // The pale sand shelf falls away in channels. Their changing depth is
    // especially visible from the 55 m race altitude.
    float offshoreBlue = smoothstep(22.0,192.0,offshore+(banks-.5)*75.0);
    float3 scattering = lerp(float3(.058,.651,.674),float3(.048,.303,.509),offshoreBlue);
    float3 water = lerp(scattering,bottom,transmission);
    water *= .94 + .07 * banks + .055*wind.z;
    // Blend in radiance space to keep bright sky reflections visible at oblique angles.
    float energy = saturate(.035 + .96*fresnel);
    water = sqrt(lerp(water*water, reflection*reflection, energy));
    float3 sun = normalize(float3(-.56,.61,.56));
    float h = saturate(dot(normal,normalize(sun+view)));
    float glint = pow(h,520.0)*.8 + pow(h,55.0)*.12;
    water += float3(1.0,.91,.69)*glint;
    // Sparse whitecaps ride the moving swell. Suppress subpixel detail near
    // the horizon, where thousands of bright facets otherwise flicker.
    float cap = smoothstep(.19,.38,swell.x) * smoothstep(.16,.48,wind.z);
    water = lerp(water,float3(.78,.89,.89),.47*cap*resolved*smoothstep(9.0,45.0,offshore));
    return water;
}

float3 coastBeach(float3 world, float3 eye, float offshore, float seconds)
{
    float2 p = world.xz;
    float field = coastBrush(p*.045);
    float2 warp = float2(coastNoise(p*.026),coastNoise(p*.031+20.0))-.5;
    float2 uv = p/14.6 + warp*.26;
    float2 alternate = float2(.809*uv.x-.588*uv.y,.588*uv.x+.809*uv.y)*.81 + 3.4;
    float3 sand = lerp(SampleSand(uv), SampleSand(alternate), smoothstep(.30,.73,field));
    float band = coastNoise(float2(p.x*.065,p.y*.13));
    sand *= float3(1.04,1.04,1.045) * (.88+.18*field+.055*band);
    float wet = smoothstep(-11.0,0.0,offshore + 1.6*sin(p.x*.089) + 2.7*field);
    float3 saturatedSand = sand * float3(.66,.70,.70);
    float3 view = normalize(eye-world);
    float gloss = .025 + .68 * pow(1.0-saturate(view.y),5.0);
    float3 wetSky = coastSky(float3(-view.x,max(.02,view.y),-view.z),seconds);
    float recentlyWashed = smoothstep(-6.5,-.3,offshore+2.5*field);
    float3 wetSand = sqrt(lerp(saturatedSand*saturatedSand,wetSky*wetSky,gloss*recentlyWashed));
    sand = lerp(sand,wetSand,wet);
    float vegetation = 1.0 - smoothstep(-96.0,-63.0,offshore+15.0*(field-.5));
    float meadow = coastBrush(float2(.023*p.x,.035*p.y)+13.7);
    float3 grass = lerp(float3(.48,.59,.37),float3(.22,.405,.29),
                        smoothstep(.22,.78,meadow+.24*(field-.5)));
    sand = lerp(sand,grass*(.91+.18*band),vegetation);
    float2 hut = abs((p-float2(25.2,-79.2))/float2(6.4,3.7));
    return sand*(.71+.29*smoothstep(.82,1.23,max(hut.x,hut.y)));
}

float foamVeins(float2 p)
{
    float2 warp = SampleWaves(p*.071).xy;
    float3 a = SampleWaves(p*.107 + warp*.038);
    float3 b = SampleWaves(p*.24 - warp*.024);
    float cells = abs(a.z + .38*b.z);
    return 1.0-smoothstep(.05,.23,cells);
}

float3 coastTerrain(float3 world, float3 eye, float3 baseColor, float surfaceTag, float seconds)
{
    float2 p = world.xz;
    float distanceToEye = length(eye-world);
    float3 surface = baseColor;
    if (surfaceTag < 48.0)
    {
        float shore = coastShore(world.x);
        float offshore = world.z - shore;
        // The run-up advances and retreats along irregular, shore-parallel wave fronts.
        float variation = coastNoise(float2(p.x*.084,seconds*.073));
        float phase = seconds*.69 + p.x*.034 + 2.4*coastNoise(float2(p.x*.028,0.0));
        float wash = offshore + 2.3*sin(phase) + 1.05*sin(phase*1.61+.7) + 1.45*(variation-.5);
        if (wash < .85)
            surface = coastBeach(world, eye, offshore, seconds);
        if (wash > -.28)
        {
            float3 water = coastOcean(world,eye,offshore,seconds);
            surface = lerp(surface,water,smoothstep(-.28,.85,wash));
        }
        if (wash > -1.7 && wash < 26.0)
        {
            float2 foamP = float2(p.x + seconds*.15, wash*.74 - seconds*.28);
            float lace = foamVeins(foamP);
            float churn = coastNoise(foamP*float2(.38,.72));
            float edge = abs(wash + (churn-.5)*.90);
            float leading = (1.0-smoothstep(.05,.50,edge))*(.56+.44*lace);
            float residue = smoothstep(-.12,.4,wash)*(1.0-smoothstep(.55,3.5,wash)) * (.25+.65*lace);
            float crestPhase = wash*.71 + seconds*.72 + 2.4*variation + .63*sin(p.x*.31);
            float curls = smoothstep(.68,.97,cos(crestPhase)) * smoothstep(.13,.72,churn+.21*lace);
            float breaks = curls*smoothstep(.9,3.0,wash)*(1.0-smoothstep(4.0,24.0,wash));
            float foam = saturate(leading + residue*.73 + breaks*(.30+.70*lace));
            surface = lerp(surface,float3(.94,.974,.952),foam);
        }
    }
    else if (surfaceTag < 110.0)
    {
        float2 uv = p + world.y * float2(0.49, 0.64);
        float forest = coastBrush(uv * 0.15);
        float terraces = coastBrush(uv * 0.025 + float2(6.2, -18));
        // Sample the same elevation map used by the reflection pass for a
        // continuous slope normal across triangle edges.
        float dx = SampleReflectionTerrain(p+float2(8,0)).a - SampleReflectionTerrain(p-float2(8,0)).a;
        float dz = SampleReflectionTerrain(p+float2(0,8)).a - SampleReflectionTerrain(p-float2(0,8)).a;
        float3 hillside = normalize(float3(-255.0*dx,16.0,-255.0*dz));
        float sunlight = dot(hillside,normalize(float3(-.56,.61,.56)));
        float canopy = smoothstep(.30,.73,forest*.70+terraces*.30);
        float3 localColor = baseColor * lerp(float3(.59,.69,.83),float3(1.18,1.13,.94),smoothstep(.05,.94,sunlight));
        localColor *= .85+.27*canopy;
        float aerial = smoothstep(400, 2300, distanceToEye);
        surface = lerp(localColor, float3(0.29, 0.48, 0.55) + 0.13 * localColor, aerial * 0.83);
        float rock = (1.0-smoothstep(.56,.86,hillside.y)) * smoothstep(.32,.70,terraces);
        surface = lerp(surface, float3(.42,.49,.48)*(.80+.29*canopy+.16*sunlight), rock*(1.0-.65*aerial));
    }
    else if (surfaceTag < 170.0)
    {
        float leaf = coastBrush((world.xz + world.y * float2(0.51, 0.87)) * 1.35);
        float lit = smoothstep(0.40, 0.68, leaf);
        surface = baseColor * (0.67 + 0.49 * lit) + float3(0.037, 0.055, 0.006) * lit;
    }
    else if (surfaceTag < 200.0)
    {
        float stone = coastBrush(p * 0.64 + world.y * float2(0.86, 1.3));
        float seams = coastNoise(float2(world.x * 0.39 + world.y * 0.72, world.z * 0.61));
        surface = baseColor * (0.75 + 0.48 * smoothstep(0.32, 0.64, stone));
        surface *= 0.76 + 0.24 * smoothstep(0.22, 0.37, seams);
        float tide = smoothstep(0.27, 0.85, world.y);
        surface *= 0.68 + 0.32 * tide;
        surface = lerp(surface, float3(0.74, 0.91, 0.87), (1.0 - smoothstep(0.08, 0.29, world.y)) * 0.65);
    }
    else
    {
        float weathering = coastNoise((p + world.y * float2(0.3, 1.4)) * 3.5);
        surface *= 0.94 + 0.10 * weathering;
    }
    if (surfaceTag < 110.0)
    {
        float treeShade = SampleGroveShade(p);
        surface *= lerp(float3(1.0, 1.0, 1.0), float3(0.60, 0.68, 0.76), treeShade);
    }
    float haze = 1.0 - exp(-0.00023 * distanceToEye);
    return saturate(lerp(surface, float3(0.56, 0.77, 0.86), haze * 0.77));
}
