using Core.Render.Data.Shaders;
using Core.Resources.Data.Shaders;
using Vortice.D3DCompiler;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public class D3D11ShaderCompiler : IShaderCompiler
    {
        public byte[] Compile(string hlslSource, ShaderData data, string cachePath = null)
        {
            try
            {
                if (ShouldRecompile(hlslSource, cachePath))
                {
                    var bytecode = GetBytecode(hlslSource, data);
                    SaveCache(cachePath, bytecode);
                    return bytecode;
                }

                return File.ReadAllBytes(cachePath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ошибка компиляции шейдера: " + ex.Message);
            }
        }

        private static bool ShouldRecompile(string hlslSource, string cachePath)
        {
            if (string.IsNullOrEmpty(cachePath) || !File.Exists(cachePath))
                return true;

            if (string.IsNullOrEmpty(hlslSource) || !File.Exists(hlslSource))
                return true;

            var sourceTime = File.GetLastWriteTimeUtc(hlslSource);
            var cacheTime = File.GetLastWriteTimeUtc(cachePath);

            return sourceTime > cacheTime;
        }

        private static byte[] GetBytecode(string source, ShaderData data)
        {
            string profile = GetShaderProfile(data.Type);
            var result = Compiler.Compile(source, data.EntryPoint, "shader.hlsl", profile, ShaderFlags.None, EffectFlags.None);

            return result.ToArray();
        }

        private static void SaveCache(string cachePath, byte[] bytecode)
        {
            if (!string.IsNullOrEmpty(cachePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(cachePath));
                File.WriteAllBytes(cachePath, bytecode);
            }
        }

        private static string GetShaderProfile(ShaderType type)
        {
            return type switch
            {
                ShaderType.Vertex => "vs_5_0",
                ShaderType.Pixel => "ps_5_0",
                ShaderType.Geometry => "gs_5_0",
                ShaderType.Hull => "hs_5_0",
                ShaderType.Domain => "ds_5_0",
                ShaderType.Compute => "cs_5_0",
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }
    }
}