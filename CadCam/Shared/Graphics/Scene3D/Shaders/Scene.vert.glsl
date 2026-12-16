layout(location = 0) in vec3 position;
layout(location = 1) in vec3 normalOrEnd;
layout(location = 2) in vec3 quadFacing;

uniform mat4 worldToClip;
uniform mat4 model;
uniform mat4 normalTransform;
uniform vec3 eye;
uniform int perspective;
uniform int lightCount;
uniform vec3 lightDirections[16];
uniform vec3 lightColors[16];
uniform vec3 ambient;
uniform vec3 frontDiffuse;
uniform vec3 frontEmission;
uniform vec4 frontSpecular;
uniform vec3 backDiffuse;
uniform vec3 backEmission;
uniform vec4 backSpecular;
uniform float pipeBrightness;
uniform vec2 viewport;
uniform vec3 strokeOffset;
uniform vec3 strokeColor;
uniform float thickness;
uniform float depthOffset;

out vec3 frontColor;
out vec3 backColor;
out vec2 dashCoordinates;

vec3 shade(vec3 normal, vec3 toEye, vec3 diffuse, vec3 emission, vec4 specular)
{
    bool specularEnabled = specular.w > 0.0 && any(notEqual(specular.xyz, vec3(0.0)));
    if (!specularEnabled && all(equal(diffuse, vec3(0.0))))
        return emission;

    vec3 light = ambient;
    vec3 highlight = vec3(0.0);
    for (int i = 0; i < lightCount; ++i)
    {
        float intensity = dot(normal, lightDirections[i]);
        if (intensity <= 0.0)
            continue;
        light += intensity * lightColors[i];
        if (specularEnabled)
        {
            vec3 halfway = normalize(lightDirections[i] + toEye);
            highlight += lightColors[i] * pow(max(dot(normal, halfway), 0.0), specular.w);
        }
    }
    return min(diffuse * light + emission + specular.xyz * highlight, vec3(1.0));
}

void stroke()
{
    vec4 a = worldToClip * vec4(position + strokeOffset, 1.0);
    vec4 b = worldToClip * vec4(normalOrEnd + strokeOffset, 1.0);
    float da = a.z + a.w;
    float db = b.z + b.w;
    if (da < 0.0 && db < 0.0)
    {
        gl_Position = vec4(0.0, 0.0, -2.0, 1.0);
        return;
    }
    if (da < 0.0)
        a = mix(a, b, da / (da - db));
    else if (db < 0.0)
        b = mix(b, a, db / (db - da));

    vec2 direction = (b.xy / b.w - a.xy / a.w) * viewport * 0.5;
    float lengthInPixels = length(direction);
    vec2 tangent = lengthInPixels > 0.0001 ? direction / lengthInPixels : vec2(1.0, 0.0);
    vec2 perpendicular = vec2(-tangent.y, tangent.x);
    bool start = gl_VertexID < 2;
    float side = gl_VertexID % 2 == 0 ? 1.0 : -1.0;
    gl_Position = start ? a : b;
    vec2 offset = side * perpendicular;
    if (lengthInPixels <= 0.0001)
        offset += start ? -tangent : tangent;
    gl_Position.xy += offset * thickness / viewport * gl_Position.w;
    if (perspective == 0)
        gl_Position.z = max(-gl_Position.w, gl_Position.z - 2.0 * depthOffset * gl_Position.w);
    float majorLength = max(abs(direction.x), abs(direction.y));
    dashCoordinates = vec2(start ? 0.0 : majorLength, 1.0) * gl_Position.w;
    frontColor = strokeColor;
}

void main()
{
    if (thickness > 0.0)
    {
        stroke();
        return;
    }

    vec4 world = model * vec4(position, 1.0);
    gl_Position = worldToClip * world;
    vec3 normal = normalize(mat3(normalTransform) * normalOrEnd);
    vec3 toEye = perspective != 0 ? normalize(eye - world.xyz) : eye;
    if (pipeBrightness > 0.0)
    {
        bool back = dot(quadFacing, eye) < 0.0;
        vec3 n = back ? -normal : normal;
        float diffuse = max(dot(n, lightDirections[0]), 0.0);
        float highlight = pow(max(dot(n, normalize(lightDirections[0] + eye)), 0.0), 20.0);
        frontColor = (frontDiffuse * (0.48 + 0.62 * diffuse) + vec3(54.0 / 255.0 * highlight))
            * min(pipeBrightness, back ? 0.56 : 1.0);
        return;
    }
    frontColor = shade(normal, toEye, frontDiffuse, frontEmission, frontSpecular);
    backColor = shade(-normal, toEye, backDiffuse, backEmission, backSpecular);
}
