using Vortice.Direct3D;
using Vortice.Direct3D11.Shader;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public static class D3D11ShaderReflectionUtils
    {
        public static int GetMaxCBufferSize(ID3D11ShaderReflection reflection, int currentMax)
        {
            var desc = reflection.Description;
            int max = currentMax;

            for (uint i = 0; i < desc.ConstantBuffers; i++)
            {
                var cbDesc = reflection.GetConstantBufferByIndex(i).Description;
                if (cbDesc.Size > max)
                    max = (int)cbDesc.Size;
            }

            return max;
        }

        public static bool HasUserDefinedInputs(ID3D11ShaderReflection reflection)
        {
            var description = reflection.Description;

            for (int i = 0; i < description.InputParameters; i++)
            {
                var param = reflection.GetInputParameterDescription((uint)i);

                if (param.SystemValueType == SystemValueType.Undefined)
                    return true;
            }

            return false;
        }
    }
}