struct VS_INPUT
{
    float3 Position : POSITION;
    float3 Normal : NORMAL;
    float3 Tangent : TANGENT;
    float2 UV : TEXCOORD;
    float4 Color : COLOR;
};

struct VS_OUTPUT
{
    float4 Position : SV_POSITION;
    float3 WorldNormal : NORMAL;
    float3 WorldTangent : TANGENT;
    float3 WorldBitangent : TEXCOORD1;
    float2 UV : TEXCOORD2;
};

cbuffer GeometryConstants : register(b0)
{
    matrix World;
    matrix WorldViewProjection;
    float4 AlbedoColor;
    float Metallic;
    float Roughness;
    float Emmision;
    float HasNormalMap;
};

VS_OUTPUT main(VS_INPUT input)
{
    VS_OUTPUT output;
    
    output.Position = mul(WorldViewProjection, float4(input.Position, 1.0f));
    output.WorldNormal = normalize(mul(input.Normal, (float3x3) World));
    output.WorldTangent = normalize(mul(input.Tangent, (float3x3) World));
    output.WorldBitangent = normalize(cross(output.WorldNormal, output.WorldTangent));
    output.UV = input.UV;
    
    return output;
}