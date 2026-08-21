Texture2D albedoTexture : register(t0);
Texture2D normalTexture : register(t1);

SamplerState samplerState : register(s0);

cbuffer GeometryConstants : register(b0)
{
    matrix World;
    matrix WorldViewProjection;
    float4 AlbedoColor;
    float Metallic;
    float Roughness;
    float Emission;
    float Padding;
};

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

struct PS_OUTPUT
{
    float4 AlbedoOpacity : SV_Target0; // Color, Opacity
    float4 NormalData : SV_Target1;    // Normal [-1, 1], 1.0
    float4 MaterialProps : SV_Target2; // Rough, Metal, AO, Emissive
};

PS_OUTPUT PS_Main(VS_OUTPUT input)
{
    PS_OUTPUT output;
    
    float4 baseColor = albedoTexture.Sample(samplerState, input.UV);
    output.AlbedoOpacity = baseColor * AlbedoColor;
   
    float3 mapN = normalTexture.Sample(samplerState, input.UV).rgb * 2.0 - 1.0;
    float3x3 TBN = float3x3(input.WorldTangent, input.WorldBitangent, input.WorldNormal);
    
    output.NormalData = float4(normalize(mul(mapN, TBN)), 1.0);
    output.MaterialProps = float4(Roughness, Metallic, Emission, 1.0);
    
    return output;
}

VS_OUTPUT VS_Main(VS_INPUT input)
{
    VS_OUTPUT output;
    
    output.Position = mul(WorldViewProjection, float4(input.Position, 1.0f));
    output.WorldNormal = normalize(mul(input.Normal, (float3x3) World));
    output.WorldTangent = normalize(mul(input.Tangent, (float3x3) World));
    output.WorldBitangent = normalize(cross(output.WorldNormal, output.WorldTangent));
    output.UV = input.UV;
    
    return output;
}