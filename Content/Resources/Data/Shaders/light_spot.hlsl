Texture2D GBufferAlbedo : register(t0);
Texture2D GBufferNormal : register(t1);
Texture2D GBufferPBR : register(t2);
Texture2D DepthBuffer : register(t3);
Texture2DArray ShadowMapArray : register(t4);
SamplerState samplerState : register(s0);
SamplerComparisonState ShadowSampler : register(s1);

cbuffer LightConstants : register(b0)
{
    matrix InverseViewProjection;
    
    float3 CameraPosition;
    float LightIntensity;
    
    float3 LightPosition;
    float LightRange;
    
    float3 LightColor;
    float OuterAngleCos;
    
    float3 LightDirection;
    float InnerAngleCos;
    
    matrix WorldToLightClip;
    
    float ShadowAtlasIndex;
    float3 Padding;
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

float GetShadowFactor(float3 worldPos)
{
    if (ShadowAtlasIndex < 0)
        return float4(1, 0, 0, 1); // Красный = нет слота

    float4 lightClipPos = mul(WorldToLightClip, float4(worldPos, 1.0));
    float3 projCoords = lightClipPos.xyz / lightClipPos.w;
    
    projCoords.xy = projCoords.xy * 0.5 + 0.5;
    projCoords.y = 1.0 - projCoords.y;

    return float4(saturate(projCoords.x), saturate(projCoords.y), saturate(projCoords.z), 1.0);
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
    denom = denom * denom;
    
    return num / max(denom, EPS);
}

float GeometrySchlickGGX(float NdotV, float roughness)
{
    float r = (roughness + 1.0);
    float k = (r * r) * 0.125;
    
    float num = NdotV;
    float denom = NdotV * (1.0 - k) + k;
    
    return num / max(denom, EPS);
}

float GeometrySmith(float NdotV, float NdotL, float roughness)
{
    float ggx1 = GeometrySchlickGGX(NdotV, roughness);
    float ggx2 = GeometrySchlickGGX(NdotL, roughness);
    
    return ggx1 * ggx2;
}

float3 CalculateDirectLighting(
    float3 albedo, float3 normal, float roughness, float metallic,
    float3 viewDir, float NdotV, float3 lightDir, float attenuation,
    float3 lightColor, float lightIntensity)
{
    float NdotL = saturate(dot(normal, lightDir));
    if (NdotL <= 0.0)
        return float3(0.0, 0.0, 0.0); // Грань отвернута от света

    float3 halfDir = normalize(lightDir + viewDir);
    float NdotH = saturate(dot(normal, halfDir));
    float HdotV = saturate(dot(halfDir, viewDir));
    
    // BRDF
    float3 F0 = lerp(float3(0.04, 0.04, 0.04), albedo, metallic);
    float3 F = FresnelSchlick(HdotV, F0);
    float D = DistributionGGX(NdotH, roughness);
    float G = GeometrySmith(NdotV, NdotL, roughness);

    // Specular
    float3 numerator = D * G * F;
    float denominator = 4.0 * max(NdotV * NdotL, EPS);
    float3 specular = numerator / denominator;

    // Diffuse
    float3 kD = (float3(1.0, 1.0, 1.0) - F) * (1.0 - metallic) * INV_PI;
    float3 diffuse = kD * albedo;

    float3 radiance = lightColor * lightIntensity * attenuation;
    
    return (diffuse + specular) * radiance * NdotL;
}

float4 PS_Main(PS_INPUT input) : SV_TARGET
{
    float depth = DepthBuffer.Sample(samplerState, input.UV).r;
    if (depth >= 0.9999)
        return float4(0.0, 0.0, 0.0, 0.0);

    float3 albedo = GBufferAlbedo.Sample(samplerState, input.UV).rgb;
    float3 normal = GBufferNormal.Sample(samplerState, input.UV).rgb;
    
    float roughness = GBufferPBR.Sample(samplerState, input.UV).r;
    float metallic = GBufferPBR.Sample(samplerState, input.UV).g;
    float emissionStrength = GBufferPBR.Sample(samplerState, input.UV).b;
    
    float3 worldPos = ReconstructWorldPosition(input.UV, depth);
    float3 viewDir = normalize(CameraPosition - worldPos);
    float NdotV = saturate(dot(normal, viewDir));

    float3 toLight = LightPosition - worldPos;
    float distance = length(toLight);
    float3 lightDir = toLight / max(distance, EPS);

    float distAttenuation = saturate(1.0 - (distance / max(LightRange, EPS)));
    
    float cosAngle = dot(LightDirection, lightDir);  
    float spotFactor = smoothstep(OuterAngleCos, InnerAngleCos, cosAngle);
    
    float totalAttenuation = distAttenuation * spotFactor;

    float shadowFactor = GetShadowFactor(worldPos);
    
    float3 lightContribution = CalculateDirectLighting(
        albedo, normal, roughness, metallic,
        viewDir, NdotV, lightDir, totalAttenuation,
        LightColor, LightIntensity
    );

    lightContribution *= shadowFactor;
    lightContribution += albedo * emissionStrength;
    
    lightContribution = float3(shadowFactor, shadowFactor, shadowFactor);

    return float4(lightContribution, 1.0);
    
    //depth = ShadowMapArray.SampleLevel(samplerState, float3(input.UV, 0), 0).r;
    
    //float linearDepth = (0.1 * 100) / (100 - depth * (100 - 0.1));
    //float visualDepth = saturate(linearDepth / 100);
        
    //return float4(visualDepth, visualDepth, visualDepth, 1.0);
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