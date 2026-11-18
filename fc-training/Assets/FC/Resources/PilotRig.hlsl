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
float3 pilotAnimate(float3 p, inout float3 n, float tag, float4 body, float4 flow,
                    float4 propulsion, float4 dynamics, float4 turn, float pilot)
{
    float speed = min(body.x, 1.0), bank = body.y, slope = body.z, brake = body.w;
    float dash = smoothstep(1.0, 1.28, body.x);
    float side = p.x < 0.0 ? -1.0 : 1.0;
    float lead = (pilot < .5 || (pilot > 1.5 && pilot < 2.5)) ? 1.0 : -1.0;
    float drive = propulsion.y * (1.0 - dash) * (1.0 - brake);
    float phase = flow.z*.20 + pilot*1.3;
    float shift = sin(phase) * (1.0 - .92*speed);
    float breath = sin(flow.z*.13 + pilot*.8);
    float hipBank = dynamics.y;
    float inside = side*bank;
    float hardBank = smoothstep(.38,.94,abs(bank));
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
        float3 elbow = float3(side*.213,.111,.066);
        float reach = leading ? flow.w : 0.0;
        if (tag == 11.0)
        {
            float3 wrist = float3(side*.209,.027,-.130);
            float palm = smoothstep(-.024, .030, dot(p-wrist, normalize(wrist-elbow)));
            jointTurn(p, n, wrist, palm*float3(-.10*reach + .12*brake, -.08*bank, side*.12*brake));
            float bend = -.10*(1.0-speed) - inside*(.12+.21*hardBank) - .38*brake - .29*reach;
            float flex = smoothstep(0.0,.065,dot(p-elbow,normalize(wrist-elbow)));
            jointTurn(p, n, elbow, flex*float3(bend,0,0));
        }
        // Both hands follow the flanks. Only an attempted tag swings the scoring arm forward.
        float weight = tag == 11.0 ? 1.0 : smoothstep(-.03,.085,dot(p-shoulder,normalize(elbow-shoulder)));
        float open = .13*(1.0-speed) + .60*brake + .19*hardBank*max(0.0,-inside);
        jointTurn(p, n, shoulder, weight*float3(-2.49*reach - .18*brake + .04*drive + .05*slope + .13*turn.w,
            -side*open + .04*(bank-hipBank), side*.13*reach + bank*.10));
    }
    else if (leg)
    {
        float3 hip = float3(side*.091,-.024,-.152);
        float3 knee = float3(side*.119,-.158,-.522);
        if (tag == 21.0)
        {
            float bend = .20*(1.0-speed) - .39*speed - .05*dash + brake*.66
                       + side*hipBank*.15 + slope*.08 - turn.w*.07;
            jointTurn(p, n, knee, float3(bend*smoothstep(.011,.09,length(p-knee)),0,0));
        }
        float swing = .10 + .05*slope + side*hipBank*.06;
        float openHip = side*(.083*speed - .22*brake) + hipBank*.055;
        float weight = smoothstep(.050,.18,length(p-hip));
        jointTurn(p, n, hip, weight*float3(swing, openHip, 0));
    }
    else if (hair || head)
    {
        float3 neck = float3(0,.317,.398);
        p.x *= .91;
        p.z = .455 + (p.z - .455)*.96;
        // The face acquires the new heading before the chest. Long strands inherit
        // progressively less neck rotation and carry the later gust at their tips.
        float hairWeight = hair ? (tag-160.0)/60.0 : 0.0;
        float headFollow = 1.0 - .46*hairWeight*hairWeight;
        jointTurn(p, n, neck, headFollow*float3(.21*slope-.14*brake-.43*turn.y+.12*turn.w,
            .56*turn.x-.18*bank, .19*bank));
        if (hair)
        {
            float w = hairWeight;
            float gust = lerp(flow.x,turn.z,smoothstep(.20,.92,w));
            float ripple = flow.z + p.z*5.6 + p.x*8.7;
            p.x += w*(gust*.28 + (.020+.037*speed)*sin(ripple) + .016*sin(ripple*1.7));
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
    float yaw = .29*bank - .10*hipBank + lead*flow.w*.20 - shift*.048;
    float shoulderRoll = -.63*bank + .49*hipBank;
    jointTurn(p, n, float3(0,.014,-.068), chest*float3(-breath*.040 - brake*.14 + dash*.07 - .16*turn.w,
                                                       yaw, shoulderRoll));
    float pitch = -.82*(1.0-speed) + .10*speed + .20*slope - .50*brake - .17*turn.w;
    jointTurn(p, n, float3(0,.035,-.05), float3(pitch,0,-hipBank*.55 + shift*.053));
    return p;
}
