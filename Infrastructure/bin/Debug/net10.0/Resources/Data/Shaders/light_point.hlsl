Texture2D GBufferAlbedo : register(t0);
Texture2D GBufferNormal : register(t1);
Texture2D GBufferPBR : register(t2);
Texture2D DepthBuffer : register(t3);
TextureCubeArray ShadowMapArray : register(t4);

SamplerState AnisotropicSampler : register(s0);
SamplerComparisonState ShadowSampler : register(s1);

cbuffer LightConstants : register(b0)
{
    matrix InverseViewProjection;
    
    float3 CameraPosition;
    float LightIntensity;
    
    float3 LightPosition;
    float LightRange;
    
    float3 LightColor;
    int ShadowAtlasIndex;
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
static const float PCF_BIAS = 0.00025;
static const float NEAR_PLANE = 0.1;

static const int PCF_RADIUS = 1;
static const float PCF_TEXEL_ANGLE = 0.002;
static const float TOTAL_SAMPLES = (PCF_RADIUS * 2 + 1) * (PCF_RADIUS * 2 + 1);

float CalculatePCF(float3 lightDir, float biasedRefDepth)
{
    float shadow = 0.0;

    for (int x = -PCF_RADIUS; x <= PCF_RADIUS; x++)
    {
        for (int y = -PCF_RADIUS; y <= PCF_RADIUS; y++)
        {
            float3 offsetDir = lightDir + float3(x, y, 0) * PCF_TEXEL_ANGLE;
            shadow += ShadowMapArray.SampleCmpLevelZero(ShadowSampler, float4(offsetDir, ShadowAtlasIndex), biasedRefDepth);
        }
    }
    
    return shadow / TOTAL_SAMPLES;
}

float GetShadowFactor(float3 lightDir, float distance)
{
    if (ShadowAtlasIndex < 0)
        return 1.0;

    float effectiveRange = max(LightRange - NEAR_PLANE, EPS);
    float invEffectiveRange = 1.0 / effectiveRange;
    
    float depthScale = LightRange * invEffectiveRange;
    float depthOffset = -(NEAR_PLANE * LightRange) * invEffectiveRange;
    
    float safeDistance = max(distance, NEAR_PLANE);
    float refDepth = depthScale + depthOffset / safeDistance;
    float biasedRefDepth = refDepth - PCF_BIAS;

    return CalculatePCF(lightDir, biasedRefDepth);
}

inline float MaxComponent(float3 v)
{
    return max(max(v.x, v.y), v.z);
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
    
    float3 toLight = LightPosition - worldPos;
    float distance = length(toLight);
    if (distance > LightRange)
        return float4(0.0, 0.0, 0.0, 0.0);

    float3 lightDir = toLight / max(distance, EPS);
    float attenuation = saturate(1.0 - (distance / LightRange));

    float majorAxisDistance = MaxComponent(abs(toLight));
    
    float shadowFactor = GetShadowFactor(lightDir, majorAxisDistance);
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
        viewDir, NdotV, lightDir, attenuation,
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
    output.Position = float4(uv.x * 2.0 - 1.0, uv.y * -2.0 + 1.0, 0.0, 1.0);
    output.UV = uv;
    
    return output;
}