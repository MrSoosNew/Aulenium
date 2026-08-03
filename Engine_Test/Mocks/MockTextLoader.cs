using Core.Resources.Contract.Loaders;

namespace Engine_Test.Mocks
{
    public class MockTextLoader : ITextLoader
    {
        public string LastPath { get; private set; }
        public int LoadCount { get; private set; }
        private readonly string dataToReturn;

        public MockTextLoader(string contentToReturn)
        {
            this.dataToReturn = contentToReturn;
        }

        public string LoadText(string path)
        {
            LastPath = path;
            LoadCount++;

            return dataToReturn;
        }
    }
}