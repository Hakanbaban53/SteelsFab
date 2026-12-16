in vec3 frontColor;
in vec3 backColor;
in vec2 dashCoordinates;

uniform int materialSides;
uniform int perspective;
uniform float perspectiveDepthScale;
uniform float depthOffset;
uniform float pipeBrightness;
uniform float thickness;
uniform float dashScale;
out vec4 color;

vec3 srgb(vec3 linearColor)
{
    return mix(1.055 * pow(max(linearColor, vec3(0.0)), vec3(1.0 / 2.4)) - 0.055,
        12.92 * linearColor, lessThanEqual(linearColor, vec3(0.0031308)));
}

void main()
{
    // Use reciprocal eye depth directly. Window-space Z loses the separation
    // between the sheet and cut trace when the perspective camera is far away.
    gl_FragDepth = perspective != 0
        ? min(1.0, perspectiveDepthScale * gl_FragCoord.w + (thickness > 0.0 ? depthOffset : 0.0))
        : 1.0 - gl_FragCoord.z;
    if (thickness > 0.0)
    {
        if (dashScale > 0.0 && mod(floor(dashCoordinates.x / (dashCoordinates.y * dashScale)), 8.0) >= 6.0)
            discard;
        color = vec4(frontColor, 1.0);
    }
    else if (pipeBrightness > 0.0)
    {
        color = vec4(frontColor, 1.0);
    }
    else
    {
        int side = gl_FrontFacing ? 1 : 2;
        if ((materialSides & side) == 0)
            discard;
        color = vec4(srgb(gl_FrontFacing ? frontColor : backColor), 1.0);
    }
}
