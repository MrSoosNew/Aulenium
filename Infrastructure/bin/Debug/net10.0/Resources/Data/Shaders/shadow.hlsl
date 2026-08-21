cbuffer ShadowConstants : register(b0)
{
    matrix WorldViewProjection;
};

struct VS_IN
{
    float3 Position : POSITION;
};

struct VS_OUT
{
    float4 Position : SV_POSITION;
};

VS_OUT VS_Main(VS_IN input)
{
    VS_OUT output;
        
    output.Position = mul(WorldViewProjection, float4(input.Position, 1.0f));
    
    return output;
}

float4 PS_Main(VS_OUT input) : SV_TARGET
{
    return float4(0.0, 0.0, 0.0, 0.0);
}