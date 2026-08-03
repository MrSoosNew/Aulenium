using Core.Resources.Data.Geometries;

namespace Core.Resources.Loaders
{
    public interface IModelLoader
    {
        MeshData LoadModel(string path);
    }
}