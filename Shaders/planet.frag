#version 330 core

in vec3 vColor;
in vec2 vUV;
in vec3 vLocalPos;

uniform bool uShowUV;
uniform float uTime;
uniform float uSeaLevel;
uniform float uNoiseScale;
uniform float uIceLat;
uniform float uCloudDensity;
uniform float uCloudSpeed;
uniform float uCloudOpacity;
uniform vec3 uSeed;
uniform vec3 uSunDir;

out vec4 FragColor;

float hash3(vec3 p)
{
    return fract(sin(dot(p, vec3(127.1, 311.7, 74.7))) * 43758.5453123);
}

float valueNoise3(vec3 p)
{
    vec3 i = floor(p);
    vec3 f = fract(p);
    vec3 u = f * f * (3.0 - 2.0 * f);

    float c000 = hash3(i + vec3(0.0, 0.0, 0.0));
    float c100 = hash3(i + vec3(1.0, 0.0, 0.0));
    float c010 = hash3(i + vec3(0.0, 1.0, 0.0));
    float c110 = hash3(i + vec3(1.0, 1.0, 0.0));
    float c001 = hash3(i + vec3(0.0, 0.0, 1.0));
    float c101 = hash3(i + vec3(1.0, 0.0, 1.0));
    float c011 = hash3(i + vec3(0.0, 1.0, 1.0));
    float c111 = hash3(i + vec3(1.0, 1.0, 1.0));

    float x00 = mix(c000, c100, u.x);
    float x10 = mix(c010, c110, u.x);
    float x01 = mix(c001, c101, u.x);
    float x11 = mix(c011, c111, u.x);

    float y0 = mix(x00, x10, u.y);
    float y1 = mix(x01, x11, u.y);

    return mix(y0, y1, u.z);
}

float fbm3(vec3 p)
{
    float sum = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 5; i++)
    {
        sum += amp * valueNoise3(p);
        p *= 2.03;
        amp *= 0.5;
    }
    return sum;
}

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 1.0);
        return;
    }

    vec3 n = normalize(vLocalPos);
    float h = fbm3(n * uNoiseScale + uSeed);

    vec3 deepOcean = vec3(0.02, 0.09, 0.28);
    vec3 shallowOcean = vec3(0.08, 0.36, 0.62);
    vec3 oceanCol = mix(deepOcean, shallowOcean, smoothstep(uSeaLevel - 0.14, uSeaLevel, h));

    float e = h - uSeaLevel;
    vec3 landCol = vec3(0.84, 0.77, 0.52);
    landCol = mix(landCol, vec3(0.24, 0.56, 0.20), smoothstep(0.015, 0.045, e));
    landCol = mix(landCol, vec3(0.11, 0.34, 0.12), smoothstep(0.07, 0.14, e));
    landCol = mix(landCol, vec3(0.42, 0.36, 0.32), smoothstep(0.16, 0.23, e));
    landCol = mix(landCol, vec3(0.94, 0.96, 0.99), smoothstep(0.24, 0.30, e));

    float isLand = smoothstep(uSeaLevel - 0.008, uSeaLevel + 0.008, h);
    vec3 surface = mix(oceanCol, landCol, isLand);

    float iceNoise = fbm3(n * (uNoiseScale * 2.2) + uSeed * 0.5) * 0.16;
    float lat = abs(n.y) + iceNoise - 0.08;
    float ice = smoothstep(uIceLat - 0.03, uIceLat + 0.03, lat);
    surface = mix(surface, vec3(0.93, 0.96, 1.0), ice);

    vec3 cloudPos = n * (uNoiseScale * 1.4) + vec3(uTime * uCloudSpeed, uTime * uCloudSpeed * 0.35, -uTime * uCloudSpeed * 0.5) + uSeed * 1.7;
    float c = fbm3(cloudPos);
    float cloudMask = smoothstep(uCloudDensity, uCloudDensity + 0.18, c) * uCloudOpacity;

    float diff = max(dot(n, normalize(uSunDir)), 0.0);
    float light = 0.20 + 0.85 * diff;
    vec3 finalCol = mix(surface * light, vec3(0.98, 0.99, 1.0) * (0.30 + 0.75 * diff), cloudMask);

    FragColor = vec4(finalCol, 1.0);
}
