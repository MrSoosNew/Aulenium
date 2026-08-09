cbuffer GradientBuffer : register(b0)
{
    matrix InverseViewProjection;
    float4 TopColor;
    float4 BottomColor;
    float3 Position;
    float Range;
    float Smoothness;
    float Offset;
    float2 Padding;
};

struct PS_INPUT
{
    float4 Position : SV_POSITION;
    float2 UV : TEXCOORD0;
};

struct VS_INPUT
{
    float3 Position : POSITION;
    float2 UV : TEXCOORD0;
};

float3 GetRayDirection(float2 uv)
{
    float ndcX = uv.x * 2.0 - 1.0;
    float ndcY = 1.0 - uv.y * 2.0;
    
    float4 clipPos = float4(ndcX, ndcY, 1.0, 1.0);
    float4 worldPos = mul(InverseViewProjection, clipPos);
    
    return normalize(worldPos.xyz / worldPos.w);
}

float4 PS_Main(PS_INPUT input) : SV_TARGET
{
    float3 rayDir = GetRayDirection(input.UV);

    float halfWidth = max(Smoothness * 0.5, 0.0001);

    float edgeLow = Offset - halfWidth;
    float edgeHigh = Offset + halfWidth;

    float factor = smoothstep(edgeLow, edgeHigh, rayDir.y);

    return lerp(BottomColor, TopColor, factor);
}

PS_INPUT VS_Main(VS_INPUT input)
{
    PS_INPUT output;
    
    output.Position = float4(input.Position.xy, 1.0, 1.0);
    output.UV = input.UV;
    
    return output;
}