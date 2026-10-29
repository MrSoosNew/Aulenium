cbuffer SkyboxConstants : register(b0)
{
    matrix InverseViewProjection;
    float3 Position;
    float Range;
};

Texture2D EnvironmentMap : register(t0);

SamplerState samplerState : register(s0);

static const float PI = 3.14159265359f;
static const float TWO_PI = PI * 2.0f;

struct VS_INPUT
{
    float3 Position : POSITION;
    float2 UV : TEXCOORD0;
};

struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD0;
};

float2 DirectionToEquirectangularUV(float3 dir)
{
    float u = 0.5f + (atan2(dir.z, dir.x) / TWO_PI);
    float v = 0.5f + (asin(clamp(dir.y, -1.0f, 1.0f)) / PI);
    
    return float2(u, v);
}

float3 GetRayDirection(float2 uv)
{
    float ndcX = uv.x * 2.0f - 1.0f;
    float ndcY = 1.0f - uv.y * 2.0f;
    
    float4 clipPos = float4(ndcX, ndcY, 1.0f, 1.0f);
    float4 worldPos = mul(InverseViewProjection, clipPos);
    
    return normalize(worldPos.xyz / worldPos.w);
}

PS_INPUT VS_Main(VS_INPUT input)
{
    PS_INPUT output;
    
    output.Position = float4(input.Position.xy, 1.0f, 1.0f);
    output.UV = input.UV;
    
    return output;
}

float4 PS_Main(PS_INPUT input) : SV_TARGET
{
    float3 rayDir = GetRayDirection(input.UV);
    
    float2 panoramaUV = DirectionToEquirectangularUV(rayDir);
    
    return EnvironmentMap.Sample(samplerState, panoramaUV);
}