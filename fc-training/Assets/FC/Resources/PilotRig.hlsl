// Bind mesh uses metres, Y up and +Z toward the face. The face and fabric UVs stay in bind space.
float3 tiltX(float3 p, float a)
{
    float s = sin(a), c = cos(a);
    return float3(p.x, c*p.y - s*p.z, s*p.y + c*p.z);
}

float3 tiltY(float3 p, float a)
{
    float s = sin(a), c = cos(a);
    return float3(c*p.x + s*p.z, p.y, c*p.z - s*p.x);
}

float3 tiltZ(float3 p, float a)
{
    float s = sin(a), c = cos(a);
    return float3(c*p.x - s*p.y, s*p.x + c*p.y, p.z);
}

// Apply the same joint rotation to the surface normal and its shaded point on both clients.
void jointTurn(inout float3 p, inout float3 n, float3 pivot, float3 angles)
{
    float3 d = p - pivot;
    p = pivot + tiltZ(tiltY(tiltX(d, angles.x), angles.y), angles.z);
    n = tiltZ(tiltY(tiltX(n, angles.x), angles.y), angles.z);
}

// Body: normalized airspeed, signed turn load, slope and braking.
// Flow: delayed sideways/vertical hair load, phase, and hand reach envelope.
float3 pilotAnimate(float3 p, inout float3 n, float tag, float4 body, float4 flow, float pilot)
{
    float speed = min(body.x, 1.0), bank = body.y, slope = body.z, brake = body.w;
    float dash = smoothstep(1.0, 1.28, body.x);
    float side = p.x < 0.0 ? -1.0 : 1.0;
    float lead = (pilot < .5 || (pilot > 1.5 && pilot < 2.5)) ? 1.0 : -1.0;
    // Phase advances on the simulation clock. These slow corrections shift weight
    // between the skates, with a smaller, delayed adjustment in the rib cage.
    float phase = flow.z*.20 + pilot*1.3;
    float shift = sin(phase) * (1.0 - .65*dash);
    float breath = sin(flow.z*.13 + pilot*.8);
    float change = clamp(bank + flow.x, -1.0, 1.0);
    bool arm = tag == 10.0 || tag == 11.0;
    bool leg = tag == 20.0 || tag == 21.0;
    bool head = tag == 30.0 || (tag >= 100.0 && tag <= 103.0);
    bool hair = tag >= 160.0 && tag <= 220.0;
    bool coat = tag >= 70.0 && tag <= 90.0;
    float chest = (arm || head || hair) ? 1.0 : (leg ? 0.0 : smoothstep(-.12, .23, p.z));
    if (arm)
    {
        bool leading = side == lead;
        float3 shoulder = float3(side*.162, .211, .274);
        float3 elbow = leading ? float3(side*.291,.184,.466) : float3(side*.342,.158,.120);
        float reach = leading ? flow.w : 0.0;
        float drift = shift * (1.0 - reach);
        if (tag == 11.0)
        {
            float3 wrist = leading ? float3(side*.330,.228,.674) : float3(side*.517,.116,.028);
            float palm = smoothstep(-.024, .030, dot(p-wrist, normalize(wrist-elbow)));
            jointTurn(p, n, wrist, palm*float3(.09*side*drift - .17*reach + .24*brake,
                                             -.14*bank, side*(.16*brake - .14*reach)));
            float bend = (leading ? .27 : -.42) + (leading ? .30 : -.23)*(1.0-speed)
                         + side*bank*.31 + brake*.42 - reach*.57 + side*drift*.14;
            float flex = smoothstep(.004,.06,length(p-elbow));
            jointTurn(p, n, elbow, flex*float3(bend, side*((leading ? -.35 : .58)*speed + reach*.32), 0));
        }
        float weight = smoothstep(.035,.15,length(p-shoulder));
        float spread = side*((leading ? -.28 : .49)*speed + (leading ? .20 : .32)*(1.0-speed)
                            - brake*.59 + dash*.19 - side*drift*.10);
        jointTurn(p, n, shoulder, weight*float3((leading ? .29 : -.22)*speed - slope*.35 - reach*.47 + side*drift*.12,
                                                spread + change*.21,
                                                side*(.16*(1.0-speed)+brake*.44) + bank*.52));
    }
    else if (leg)
    {
        bool raised = side == ((pilot > .5 && pilot < 2.5) ? -1.0 : 1.0);
        float3 hip = float3(side*.091,-.024,-.152);
        float3 knee = raised ? float3(side*.164,-.115,-.492) : float3(side*.119,-.158,-.522);
        if (tag == 21.0)
        {
            float bend = (raised ? .58 : .38)*(1.0-speed) + (raised ? -.20 : .04)*speed
                       + brake*.70 + side*bank*.45 + slope*.18 + side*shift*(raised ? .21 : .14) - dash*.15;
            jointTurn(p, n, knee, float3(bend*smoothstep(.011,.09,length(p-knee)),0,0));
        }
        float swing = .18*(1.0-speed) - .09*speed + side*bank*.19 - side*shift*.08;
        float openHip = side*(brake*.36 + .17*(1.0-speed)) + bank*.19 + change*.19;
        float weight = smoothstep(.050,.18,length(p-hip));
        jointTurn(p, n, hip, weight*float3(swing, openHip, 0));
    }
    else if (hair || head)
    {
        float3 neck = float3(0,.317,.398);
        p.x *= .91;
        p.z = .455 + (p.z - .455)*.96;
        jointTurn(p, n, neck, float3(.21*slope-.14*brake, bank*.48 + change*.10, bank*.10));
        if (hair)
        {
            float w = (tag-160.0)/60.0;
            float ripple = flow.z + p.z*5.6 + p.x*8.7;
            p.x += w*(flow.x*.27 + (.020+.037*speed)*sin(ripple) + .016*sin(ripple*1.7));
            p.y += w*(flow.y*.16 - .235*(1.0-speed) + .030*speed*cos(ripple));
            p.z += w*(.16*(1.0-speed) + brake*.13);
        }
    }
    else if (coat)
    {
        float w = (tag-70.0)/20.0;
        p.x += w*(flow.x*.10 + .017*sin(flow.z+side));
        p.y += w*(.014 + brake*.09 + flow.y*.06);
    }

    // Bend through the upper torso; hands and head inherit the shoulder plane while
    // the fitted jacket blends into the pelvis continuously along its length.
    float yaw = bank*.21 + change*.14 + lead*flow.w*.20 - shift*.048;
    jointTurn(p, n, float3(0,.014,-.068), chest*float3(-breath*.040 - brake*.14 + dash*.07,
                                                       yaw, change*.18 - bank*.10));
    float pitch = -.82*(1.0-speed) + .10*speed + .20*slope - .50*brake;
    jointTurn(p, n, float3(0,.035,-.05), float3(pitch,0,-bank*.63 + shift*.053));
    return p;
}
