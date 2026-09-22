Texture2D GBufferAlbedo : register(t0);
Texture2D GBufferNormal : register(t1);
Texture2D GBufferPBR : register(t2);
Texture2D DepthBuffer : register(t3);
SamplerState samplerState : register(s0);

cbuffer LightConstants : register(b0)
{
    matrix InverseViewProjection;
    
    float3 CameraPosition;
    float LightIntensity;
    
    float3 LightPosition;
    float LightRange;
    
    float3 LightColor;
    float Padding;
};

struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD;
};

struct VS_OUTPUT
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD;
};

static const float PI = 3.14159265f;
static const float INV_PI = 0.318309886f;
static const float EPS = 1e-5;

float3 ReconstructWorldPosition(float2 uv, float depth)
{
    float ndcX = uv.x * 2.0 - 1.0;
    float ndcY = 1.0 - uv.y * 2.0;
    float4 clipPos = float4(ndcX, ndcY, depth, 1.0);
    float4 worldPos = mul(InverseViewProjection, clipPos);
    
    return worldPos.xyz / worldPos.w;
}

float4 PS_Main(PS_INPUT input) : SV_TARGET
{
    float depth = DepthBuffer.Sample(samplerState, input.UV).r;
    
    if (depth >= 0.9999)
        return float4(0.0, 0.0, 0.0, 0.0);
        
    float3 worldPos = ReconstructWorldPosition(input.UV, depth);
        
    float3 toLight = LightPosition - worldPos;
    float distance = length(toLight);
    
    if (distance > LightRange)
        return float4(0.0, 0.0, 0.0, 0.0);

    float3 albedo = GBufferAlbedo.Sample(samplerState, input.UV).rgb;    
    
    float3 lightContribution = albedo * LightColor * LightIntensity;
    
    return float4(lightContribution, 1.0);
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