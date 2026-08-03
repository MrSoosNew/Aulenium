using Core.Resources.Contract.Loaders;
using Core.Resources.Data.Render;

namespace Engine_Test.Mocks
{
    public class MockImageLoader : IImageLoader
    {
        public string LastPath { get; private set; }
        public int LoadCount { get; private set; }

        private readonly TextureData dataToReturn;

        public MockImageLoader(TextureData dataToReturn)
        {
            this.dataToReturn = dataToReturn;
        }

        public TextureData LoadImage(string path)
        {
            LastPath = path;
            LoadCount++;

            return dataToReturn;
        }
    }
}