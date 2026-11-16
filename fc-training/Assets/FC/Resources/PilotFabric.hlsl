// The red jacket, contrast yoke and back target are individually cut pieces of the Asuka mesh.
// These continuous sleeve and leg inlays follow the bind-pose joints through each animation.
float3 asukaUniform(float3 base, float3 p, float3 n, float tag, float light)
{
    float side = p.x < 0.0 ? -1.0 : 1.0;
    float3 pearl = float3(.990,.956,.945);
    float3 red = float3(.842,.245,.333);
    float3 wine = float3(.502,.166,.253);
    float3 ink = float3(.254,.201,.265);
    if (tag == 10.0 || tag == 11.0)
    {
        float3 shoulder = float3(side*.162,.211,.274);
        float3 elbow = side > 0.0 ? float3(.291,.184,.466) : float3(-.342,.158,.120);
        float3 wrist = side > 0.0 ? float3(.330,.228,.674) : float3(-.517,.116,.028);
        float3 origin = tag == 10.0 ? shoulder : elbow;
        float3 axis = (tag == 10.0 ? elbow : wrist)-origin;
        float along = dot(p-origin,axis)/dot(axis,axis);
        float outside = dot(n, normalize(float3(side*.76,.63,-.16)));
        if (tag == 10.0 || along < .965)
        {
            float edge = tag == 10.0 ? outside - (.08 + .44*along-.27*sin(3.14159*along)) :
                outside-(.52-.53*along+.12*sin(3.14159*along));
            base = lerp(red,pearl,smoothstep(-.014,.014,edge));
            float pipingEdge = edge + .057;
            base = lerp(base,ink,1.0-smoothstep(.016,.040,abs(pipingEdge)));
            base = lerp(base,wine,.70*smoothstep(.52,.93,-outside));
            // The red keyline follows the pearl shoulder cap and thins away above the elbow.
            if (tag == 10.0)
                base = lerp(base,red,(1.0-smoothstep(.025,.053,abs(edge-.78))) *
                    (1.0-smoothstep(.64,.85,along)));
            else
                base = lerp(base,ink,smoothstep(.86,.885,along));
        }
    }
    else if (tag == 255.0 && abs(p.x) > .012 && p.y > .025 && p.z > .11)
    {
        float x=abs(p.x);
        float lane=clamp((x-.012)/.145,0.0,1.0);
        // The yoke crosses the collarbone in one flowing cut, then tapers to the zip.
        // Register it in torso space so its line meets the separate sleeve at the armhole.
        float face=.51*n.z-.86*n.y;
        float shirt = smoothstep(.02,.36,face)*(1.0-smoothstep(.365,.395,p.z));
        float top = .126+.113*lane+.006*sin(3.14159*lane);
        float bottom = .126+.021*lane+.026*sin(3.14159*lane);
        float width = max(.0012,fwidth(p.y)*1.2);
        float field = smoothstep(bottom-width,bottom+width,p.y) * (1.0-smoothstep(top-width,top+width,p.y));
        float lower=.128+.045*lane+.025*sin(3.14159*lane);
        float upper=lower+.020*lane*lane;
        float insert=smoothstep(lower-width,lower+width,p.y)*(1.0-smoothstep(upper-width,upper+width,p.y));
        base = lerp(base,lerp(pearl,ink,insert),shirt*field);
    }
    else if (tag == 20.0 || tag == 21.0)
    {
        float3 hip = float3(side*.091,-.024,-.152);
        float3 knee = side > 0.0 ? float3(.164,-.115,-.492) : float3(-.119,-.158,-.522);
        float3 ankle = side > 0.0 ? float3(.202,.110,-.756) : float3(-.150,-.095,-.904);
        float3 origin = tag == 20.0 ? hip : knee;
        float3 axis = (tag == 20.0 ? knee : ankle)-origin;
        float along = dot(p-origin,axis)/dot(axis,axis);
        if (tag == 20.0 || along < .615)
        {
            float outside = side*n.x+.20*n.y;
            float edge = outside - (tag == 20.0 ? .28+.28*along-.29*sin(3.14*along) : .56-.28*along);
            base = lerp(wine,red,smoothstep(-.40,.60,outside+.34*n.y));
            base = lerp(base,pearl,smoothstep(-.017,.017,edge));
            base = lerp(base,ink,1.0-smoothstep(.019,.048,abs(edge+.078)));
            float kneeInset = tag == 20.0 ? smoothstep(.80,.98,along) : 1.0-smoothstep(.03,.24,along);
            base = lerp(base,ink,kneeInset*.67*smoothstep(.08,.75,-n.y-.18*outside));
        }
    }
    float shade = smoothstep(-.30,.31,light);
    float3 cool = float3(.70,.67,.76) + .035*max(n.y,0.0);
    if (tag == 30.0 && min(base.r,base.b) > .72) cool=float3(.86,.84,.90);
    return base*lerp(cool,float3(1.008,.991,.982),shade);
}

float piping(float signedDistance, float width)
{
    float aa = max(fwidth(signedDistance), width*.23);
    return 1.0-smoothstep(width, width+aa, abs(signedDistance));
}

// Inlays follow the sporting cut of each pilot's portrait, with a separate flexible layer
// at the inside of the elbows and the knees. All distances are in bind-pose metres.
float3 pilotUniform(float3 base, float3 p, float3 n, float tag, float light, float pilot)
{
    if (pilot < .5) return asukaUniform(base,p,n,tag,light);
    if (tag == 30.0) return base;
    bool dark = pilot < 1.5;
    bool gold = pilot > 1.5 && pilot < 2.5;
    float3 shell = dark ? float3(.167,.171,.221) : gold ? float3(.982,.969,.950) : float3(.979,.944,.982);
    float3 inset = dark ? float3(.27,.26,.33) : gold ? float3(.85,.84,.86) : float3(.84,.77,.86);
    float3 stripe = dark ? float3(1.0,.844,.194) : gold ? float3(.984,.757,.254) : float3(.796,.512,.774);
    float3 pipingColor = gold ? float3(.35,.72,.84) : dark ? float3(.925,.913,.926) : float3(.43,.33,.54);
    float3 ink = dark ? float3(.105,.109,.145) : float3(.25,.255,.324);
    float side = p.x < 0.0 ? -1.0 : 1.0;
    bool leading = side == (gold ? 1.0 : -1.0);
    float3 shoulder = float3(side*.162,.211,.274);
    float3 elbow = leading ? float3(side*.291,.184,.466) : float3(side*.342,.158,.120);
    float3 wrist = leading ? float3(side*.330,.228,.674) : float3(side*.517,.116,.028);
    if (tag == 10.0 || tag == 11.0)
    {
        float3 start = tag == 10.0 ? shoulder : elbow;
        float3 axis = (tag == 10.0 ? elbow : wrist)-start;
        float t = dot(p-start,axis)/dot(axis,axis);
        float outside = side*n.x*.83 + n.y*.57;
        if (tag == 10.0 || t < .91)
        {
            // The shoulder flash narrows into a continuous strip down the forearm.
            float edge = outside - (tag == 10.0 ? .05 + .53*t - .24*sin(t*3.14) : .49 + .23*t);
            base = lerp(shell, stripe, smoothstep(-.026,.026,edge));
            base = lerp(base, inset, .83*smoothstep(.08,.88,-outside));
            base = lerp(base, ink, .80*piping(edge+.06,.025));
            if(tag == 11.0)
                base = lerp(base, pipingColor, .9*piping(edge-.09,.018));
        }
    }
    else if (tag == 20.0 || tag == 21.0)
    {
        float3 hip = float3(side*.091,-.024,-.152);
        bool raised = side == (pilot < 2.5 ? -1.0 : 1.0);
        float3 knee = raised ? float3(side*.164,-.115,-.492) : float3(side*.119,-.158,-.522);
        float3 ankle = raised ? float3(side*.202,.110,-.756) : float3(side*.150,-.095,-.904);
        float3 start = tag == 20.0 ? hip : knee;
        float3 axis = (tag == 20.0 ? knee : ankle) - start;
        float t = dot(p-start,axis)/dot(axis,axis);
        if (tag == 20.0 || t < .56)
        {
            float edge = side*n.x + .20*n.y - (tag == 20.0 ? .58-.32*sin(2.8*t) : .45+.2*t);
            base = lerp(shell, inset, .76*smoothstep(.17,.85,-side*n.x));
            base = lerp(base, stripe, smoothstep(-.025,.025,edge));
            base = lerp(base, ink, .78*piping(edge+.07,.024));
            float kneeInset = tag == 20.0 ? smoothstep(.84,1.0,t) : 1.0-smoothstep(.0,.19,t);
            base = lerp(base, ink, .72*kneeInset*smoothstep(.0,.85,-n.y));
        }
    }
    else if (tag == 255.0 && p.z > -.235 && p.z < .354 && p.y < .29)
    {
        float x = abs(p.x);
        float3 spine = float3(0,.51,.86);
        float along = dot(p-float3(0,-.056,-.209),spine);
        float facing = .51*n.z - .86*n.y;
        float chest = smoothstep(.25,.48,along);
        // Leave the contrasting diamond emblem and collar hardware on top of the fabric.
        float dorsal = dot(p-float3(0,.255,.156),float3(0,.86,-.51));
        bool badge = abs(dot(p-float3(0,.255,.156),spine))/.089+x/.071 < 1.03 && dorsal > -.002;
        if (!badge)
        {
            float panelEdge = x - (.063 + .053*chest - .027*sin(along*10));
            base = lerp(shell, inset, smoothstep(-.005,.007,panelEdge));
            float chestArc = along - (.376 + .070*sin(min(1.0,x/.164)*2.38));
            float vest = smoothstep(.09,.67,facing)*(1.0-smoothstep(.0,.014,chestArc))*chest;
            base = lerp(base, stripe, vest*(dark ? .93 : gold ? 1.0 : .51));
            base = lerp(base, pipingColor, .94*piping(chestArc-.009,.005)*smoothstep(.0,.55,facing));
            base = lerp(base, stripe, smoothstep(.02,.045,panelEdge)*smoothstep(.39,.53,along));
            base = lerp(base, ink, .66*piping(panelEdge,.0030));
            // Front fastening and pair of back darts sewn into the fitted jersey.
            float front = smoothstep(.38,.72,facing);
            base = lerp(base, ink, front*piping(x,.006));
            base = lerp(base, pipingColor, front*.81*piping(x,.002));
            float back = smoothstep(.25,.72,-facing);
            base = lerp(base, stripe, back*.86*piping(panelEdge+.018,.005));
        }
    }
    float shadow = lerp(.72,1.0,smoothstep(-.31,.29,light));
    return base * lerp(float3(shadow*.96,shadow*.973,shadow),float3(1.02,1.008,.993),smoothstep(.48,.89,light)*.74);
}
