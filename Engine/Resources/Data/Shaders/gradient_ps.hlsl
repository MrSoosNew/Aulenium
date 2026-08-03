struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 TexCoord : TEXCOORD;
};

float4 main(PS_INPUT input) : SV_TARGET
{
    float3 color = float3(input.TexCoord.x, input.TexCoord.y, 0.5);
    return float4(color, 1.0);
}