using System.Security.Cryptography;
using System.Text;
using Core.Render.Data.Shaders;
using Core.Resources.Data.Shaders;
using Engine.Events;
using Infrastructure.Render.DirectX11.Adapters;
using Vortice.D3DCompiler;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public class D3D11ShaderCompiler : IShaderCompiler
    {
        public byte[] Compile(string hlslSource, ShaderType type, string entryPoint, string shaderName = "shader", string cachePath = null)
        {
            try
            {
                if (ShouldRecompile(hlslSource, type, entryPoint, cachePath))
                {
                    var bytecode = GetBytecode(hlslSource, type, entryPoint, shaderName);
                    SaveCache(cachePath, bytecode, hlslSource, type, entryPoint);

                    SystemEventService.Instance.Message(
                        $"Шейдер '{shaderName}' скомпилирован и сохранен в кэш",
                        EventCategory.Rendering,
                        "D3D11ShaderCompiler.Compile");

                    return bytecode;
                }

                var bytes = File.ReadAllBytes(cachePath);

                SystemEventService.Instance.Message(
                    $"Шейдер '{shaderName}' загружен из кэша",
                    EventCategory.Rendering,
                    "D3D11ShaderCompiler.Compile");

                return bytes;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка компиляции шейдера '{shaderName}': {ex.Message}", ex);
            }
        }

        private static bool ShouldRecompile(string hlslSource, ShaderType type, string entryPoint, string cachePath)
        {
            if (string.IsNullOrEmpty(cachePath) || !File.Exists(cachePath))
                return true;

            var hashPath = cachePath + ".hash";
            if (!File.Exists(hashPath))
                return true;

            var currentHash = ComputeHash(hlslSource, type, entryPoint);
            var cachedHash = File.ReadAllText(hashPath);

            return !string.Equals(currentHash, cachedHash, StringComparison.Ordinal);
        }

        private static byte[] GetBytecode(string source, ShaderType type, string entryPoint, string shaderName)
        {
            string profile = D3D11ShaderTypeAdapter.GetShaderProfile(type);
            var result = Compiler.Compile(source, entryPoint, shaderName, profile, ShaderFlags.None, EffectFlags.None);

            if (result.Length == 0)
                throw new InvalidOperationException($"Внутренние ошибки HLSL компиляции");

            return result.ToArray();
        }

        private static void SaveCache(string cachePath, byte[] bytecode, string source, ShaderType type, string entryPoint)
        {
            if (string.IsNullOrEmpty(cachePath))
                return;

            var directory = Path.GetDirectoryName(cachePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllBytes(cachePath, bytecode);

            var hashPath = cachePath + ".hash";
            var hash = ComputeHash(source, type, entryPoint);
            File.WriteAllText(hashPath, hash);
        }

        private static string ComputeHash(string source, ShaderType type, string entryPoint)
        {
            var rawData = $"{source}__{type}__{entryPoint}";
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));

            return Convert.ToHexString(hashBytes);
        }
    }
}