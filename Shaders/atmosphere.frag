#version 330 core

in vec3 vColor;
in vec2 vUV;
in vec3 vLocalPos;

uniform bool uShowUV;
uniform vec3 uCameraLocalPos;
uniform vec3 uSunDir;
uniform vec3 uAtmosColor;
uniform float uAtmosIntensity;

out vec4 FragColor;

void main()
{
    if (uShowUV)
    {
        FragColor = vec4(vUV, 0.0, 0.25);
        return;
    }

    vec3 n = normalize(vLocalPos);
    vec3 v = normalize(uCameraLocalPos - vLocalPos);
    float fresnel = pow(1.0 - max(dot(n, v), 0.0), 3.0);
    float sun = 0.35 + 0.65 * max(dot(n, normalize(uSunDir)), 0.0);
    float alpha = clamp(fresnel * uAtmosIntensity * sun, 0.0, 0.85);
    FragColor = vec4(uAtmosColor, alpha);
}
