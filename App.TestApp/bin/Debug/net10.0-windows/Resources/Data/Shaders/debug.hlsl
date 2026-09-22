Texture2D GBufferAlbedo : register(t0);
Texture2D GBufferNormal : register(t1);
Texture2D GBufferPBR : register(t2);
Texture2D DepthBuffer : register(t3);

SamplerState samplerState : register(s0);

cbuffer DebugConstants : register(b0)
{
    int DebugMode; // 0=Albedo, 1=Normals, 2=PBR, 3=Depth, 4=UV
    float NearPlane;
    float FarPlane;
    float Padding;
};

struct VS_OUTPUT
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD;
};

struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD;
};

float4 PS_Main(PS_INPUT input) : SV_TARGET
{    
    float depth = DepthBuffer.Sample(samplerState, input.UV).r;
    if (depth >= 0.999)
        return float4(1.0, 1.0, 1.0, 1.0);
    
    float4 albedoData = GBufferAlbedo.Sample(samplerState, input.UV);
    float4 normalData = GBufferNormal.Sample(samplerState, input.UV);
    float4 pbrData = GBufferPBR.Sample(samplerState, input.UV);
    
    if (DebugMode == 0)
    {
        return float4(albedoData.rgb, 1.0);
    }

    if (DebugMode == 1)
    {     
        return float4(normalData.rgb * 0.5 + 0.5, 1.0);
    }

    if (DebugMode == 2)
    {
        return float4(pbrData.r, pbrData.g, pbrData.b, pbrData.a);
    }

    if (DebugMode == 3)
    {
        float linearDepth = (NearPlane * FarPlane) / (FarPlane - depth * (FarPlane - NearPlane));
        float visualDepth = saturate(linearDepth / FarPlane);
        
        return float4(visualDepth, visualDepth, visualDepth, 1.0);
    }
    
    if (DebugMode == 4)
    {
        return float4(input.UV.x, input.UV.y, 0.5, 1.0);
    }

    return float4(0.0, 0.0, 0.0, 1.0);
}

VS_OUTPUT VS_Main(uint id : SV_VertexID)
{
    VS_OUTPUT output;
    
    float2 uv = float2((id << 1) & 2, id & 2);
    
    float x = uv.x * 2.0 - 1.0;
    float y = uv.y * -2.0 + 1.0;
    
    output.Position = float4(x, y, 0.0, 1.0);
    output.UV = uv;
    
    return output;
}