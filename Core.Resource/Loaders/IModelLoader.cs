using Core.Resource.Geometries;

namespace Core.Resource.Loaders
{
    public interface IModelLoader
    {
        MeshData LoadModel(string path);
    }
}