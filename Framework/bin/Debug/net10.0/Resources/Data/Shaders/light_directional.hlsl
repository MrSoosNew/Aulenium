Texture2D GBufferAlbedo : register(t0);
Texture2D GBufferNormal : register(t1);
Texture2D GBufferPBR : register(t2);
Texture2D DepthBuffer : register(t3);
Texture2DArray ShadowMapArray : register(t4);

SamplerState AnisotropicSampler : register(s0);
SamplerState ShadowSampler : register(s1);

cbuffer LightConstants : register(b0)
{
    matrix InverseViewProjection;
    
    matrix ViewMatrix;
    
    matrix Cascade0;
    
    matrix Cascade1;
    
    matrix Cascade2;
    
    matrix Cascade3;
    
    float3 CameraPosition;
    float LightIntensity;
    
    float3 LightDirection;
    float LightRange;
    
    float3 LightColor;
    int ShadowAtlasIndex;
    
    float4 CascadeSplitDepths;
    
    float3 LightPosition;
    float Pudding;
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

static const int SHADOW_MAP_SIZE = 2048;
static const float CASCADE_BLEND_WIDTH = 2;
static const float PCF_BIAS = 0.003;
static const int PCF_GRID_SIZE = 7;
static const float PCF_TEXEL_SIZE = 1.0 / SHADOW_MAP_SIZE;
static const int PCF_SAMPLE_SIZE = (PCF_GRID_SIZE - 1) / 2;
static const int PCF_GRID_SIZE_2 = PCF_GRID_SIZE * PCF_GRID_SIZE;

float CalculatePCF(float3 projCoords, int cascadeIndex)
{
    float shadow = 0.0;
    
    for (int x = -PCF_SAMPLE_SIZE; x <= PCF_SAMPLE_SIZE; x++)
    {
        for (int y = -PCF_SAMPLE_SIZE; y <= PCF_SAMPLE_SIZE; y++)
        {
            float2 sampleUV = projCoords.xy + float2(x, y) * PCF_TEXEL_SIZE;
            float depth = ShadowMapArray.SampleLevel(ShadowSampler, float3(sampleUV, cascadeIndex), 0).r;
            float cascadePCF = PCF_BIAS / (cascadeIndex + 1);
            shadow += (projCoords.z - cascadePCF) <= depth ? 1.0 : 0.0;
        }
    }
    
    return shadow / PCF_GRID_SIZE_2;
}

float SampleCascadeShadow(float3 worldPos, int cascadeIndex)
{
    matrix cascadeMatrix;
    if (cascadeIndex == 0)
        cascadeMatrix = Cascade0;
    else if (cascadeIndex == 1)
        cascadeMatrix = Cascade1;
    else if (cascadeIndex == 2)
        cascadeMatrix = Cascade2;
    else
        cascadeMatrix = Cascade3;

    float4 cascadePos = mul(cascadeMatrix, float4(worldPos, 1.0));
    float3 projCoords = cascadePos.xyz / cascadePos.w;
    
    projCoords.xy = projCoords.xy * 0.5 + 0.5;
    projCoords.y = 1.0 - projCoords.y;

    if (projCoords.z < 0.0 || projCoords.z > 1.0 ||
        projCoords.x < 0.0 || projCoords.x > 1.0 ||
        projCoords.y < 0.0 || projCoords.y > 1.0)
    {
        return 1.0;
    }
    
    return CalculatePCF(projCoords, cascadeIndex);
}

float GetShadowFactor(float3 worldPos)
{
    if (ShadowAtlasIndex < 0)
        return 1.0;

    float distanceFromLight = length(worldPos - LightPosition);
    if (distanceFromLight > LightRange)
        return 1.0;

    float4 viewPos = mul(ViewMatrix, float4(worldPos, 1.0));
    float viewDist = length(viewPos.xyz);
        
    int cascadeIndex = 3;
    if (viewDist < CascadeSplitDepths.x)
        cascadeIndex = 0;
    else if (viewDist < CascadeSplitDepths.y)
        cascadeIndex = 1;
    else if (viewDist < CascadeSplitDepths.z)
        cascadeIndex = 2;

    float shadow = SampleCascadeShadow(worldPos, cascadeIndex);
    
    float nextSplit;
    if (cascadeIndex == 0)
        nextSplit = CascadeSplitDepths.x;
    else if (cascadeIndex == 1)
        nextSplit = CascadeSplitDepths.y;
    else if (cascadeIndex == 2)
        nextSplit = CascadeSplitDepths.z;
    else
        return shadow;

    float distToNext = nextSplit - viewDist;
    
    if (distToNext < CASCADE_BLEND_WIDTH)
    {
        float blendFactor = 1.0 - saturate(distToNext / CASCADE_BLEND_WIDTH);
        float nextShadow = SampleCascadeShadow(worldPos, cascadeIndex + 1);
        shadow = lerp(shadow, nextShadow, blendFactor);
    }

    return shadow;
}

float3 ReconstructWorldPosition(float2 uv, float depth)
{
    float ndcX = uv.x * 2.0 - 1.0;
    float ndcY = 1.0 - uv.y * 2.0;
    float4 clipPos = float4(ndcX, ndcY, depth, 1.0);
    float4 worldPos = mul(InverseViewProjection, clipPos);
    
    return worldPos.xyz / worldPos.w;
}

float3 FresnelSchlick(float cosTheta, float3 F0)
{
    float x = saturate(1.0 - cosTheta);
    float x5 = x * x * x * x * x;
    
    return F0 + (1.0 - F0) * x5;
}

float DistributionGGX(float NdotH, float roughness)
{
    float a = roughness * roughness;
    float a2 = a * a;
    float NdotH2 = NdotH * NdotH;
    float num = a2 * INV_PI;
    float denom = NdotH2 * (a2 - 1.0) + 1.0;
    
    return num / max(denom * denom, EPS);
}

float GeometrySchlickGGX(float NdotV, float roughness)
{
    float r = (roughness + 1.0);
    float k = (r * r) * 0.125;
    
    return NdotV / max(NdotV * (1.0 - k) + k, EPS);
}

float GeometrySmith(float NdotV, float NdotL, float roughness)
{
    return GeometrySchlickGGX(NdotV, roughness) * GeometrySchlickGGX(NdotL, roughness);
}

float3 CalculateDirectLighting(
    float3 albedo, float3 normal, float roughness, float metallic,
    float3 viewDir, float NdotV, float3 lightDir, float attenuation,
    float3 lightColor, float lightIntensity)
{
    float NdotL = saturate(dot(normal, lightDir));
    if (NdotL <= 0.0)
        return float3(0.0, 0.0, 0.0);

    float3 halfDir = normalize(lightDir + viewDir);
    float NdotH = saturate(dot(normal, halfDir));
    float HdotV = saturate(dot(halfDir, viewDir));
    
    float3 F0 = lerp(float3(0.04, 0.04, 0.04), albedo, metallic);
    float3 F = FresnelSchlick(HdotV, F0);
    float D = DistributionGGX(NdotH, roughness);
    float G = GeometrySmith(NdotV, NdotL, roughness);

    float3 specular = (D * G * F) / max(4.0 * NdotV * NdotL, EPS);
    float3 kD = (float3(1.0, 1.0, 1.0) - F) * (1.0 - metallic) * INV_PI;
    float3 diffuse = kD * albedo;

    float3 radiance = lightColor * lightIntensity * attenuation;
    
    return (diffuse + specular) * radiance * NdotL;
}

float4 PS_Main(PS_INPUT input) : SV_TARGET
{
    float depth = DepthBuffer.Sample(AnisotropicSampler, input.UV).r;
    if (depth >= 0.9999)
        return float4(0.0, 0.0, 0.0, 0.0);

    float3 worldPos = ReconstructWorldPosition(input.UV, depth);
    
    float distanceFromLight = length(worldPos - LightPosition);
    if (distanceFromLight > LightRange)
        return float4(0.0, 0.0, 0.0, 0.0);

    float3 lightDir = normalize(-LightDirection);
    float shadowFactor = GetShadowFactor(worldPos);
    
    if (shadowFactor <= 0.0)
        return float4(0.0, 0.0, 0.0, 0.0);

    float3 albedo = GBufferAlbedo.Sample(AnisotropicSampler, input.UV).rgb;
    float3 normal = GBufferNormal.Sample(AnisotropicSampler, input.UV).rgb;
    float roughness = GBufferPBR.Sample(AnisotropicSampler, input.UV).r;
    float metallic = GBufferPBR.Sample(AnisotropicSampler, input.UV).g;
    float emissionStrength = GBufferPBR.Sample(AnisotropicSampler, input.UV).b;

    float3 viewDir = normalize(CameraPosition - worldPos);
    float NdotV = saturate(dot(normal, viewDir));

    float3 lightContribution = CalculateDirectLighting(
        albedo, normal, roughness, metallic,
        viewDir, NdotV, lightDir, 1.0,
        LightColor, LightIntensity
    );

    lightContribution *= shadowFactor;
    lightContribution += albedo * emissionStrength;
    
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