// Traverse the same long gravity waves in both vertex displacement and pixel normals.
// X is surface height, YZ are its horizontal derivatives in world metres.
float3 coastSwell(float2 p, float seconds)
{
    float3 phase = float3(dot(p, float2(0.050,0.126)) + seconds * 1.16,
                          dot(p, float2(-0.097,0.078)) + seconds * 1.05 + 1.9,
                          dot(p, float2(0.032,0.197)) + seconds * 1.40 + 0.7);
    float3 amplitude = float3(0.24,0.15,0.085);
    float3 slope = amplitude * cos(phase);
    return float3(dot(amplitude,sin(phase)),dot(slope,float3(0.050,-0.097,0.032)),
                  dot(slope,float3(0.126,0.078,0.197)));
}

float coastShore(float x)
{
    return -68.0 + 0.10 * x + 26.0 * (1.0 - cos(x * 0.008)) + 14.0 * sin(x * 0.017);
}

float coastWaveHeight(float2 p, float seconds)
{
    float inBay = (1.0 - smoothstep(710.0,980.0,abs(p.x))) * (1.0 - smoothstep(740.0,980.0,p.y));
    return coastSwell(p,seconds).x * smoothstep(1.0,27.0,p.y - coastShore(p.x)) * inBay;
}
