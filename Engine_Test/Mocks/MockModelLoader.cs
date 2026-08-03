using Core.Resources.Contract.Loaders;
using Core.Resources.Data.Geometries;

namespace Engine_Test.Mocks
{
    public class MockModelLoader : IModelLoader
    {
        public string LastPath { get; private set; }
        public int LoadCount { get; private set; }

        private readonly MeshData dataToReturn;

        public MockModelLoader(MeshData dataToReturn)
        {
            this.dataToReturn = dataToReturn;
        }

        public MeshData LoadModel(string path)
        {
            LastPath = path;
            LoadCount++;

            return dataToReturn;
        }
    }
}