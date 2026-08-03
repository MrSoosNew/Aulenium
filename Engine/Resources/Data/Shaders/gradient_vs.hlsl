struct VS_OUTPUT
{
    float4 Position : SV_POSITION;
    float2 TexCoord : TEXCOORD;
};

VS_OUTPUT main(uint id : SV_VertexID)
{
    VS_OUTPUT output;
    
    float2 uv = float2((id << 1) & 2, id & 2);
    
    output.Position = float4(uv * 2.0 - 1.0, 0.0, 1.0);
    output.TexCoord = uv;
    
    return output;
}