using Core.Resources.Contract.Loaders;

namespace Engine_Test.Mocks
{
    public class MockJsonLoader : IJsonLoader
    {
        public string LastPath { get; private set; }
        public int LoadCount { get; private set; }

        private readonly object dataToReturn;

        public MockJsonLoader(object dataToReturn)
        {
            this.dataToReturn = dataToReturn;
        }

        public T LoadText<T>(string path)
        {
            LastPath = path;
            LoadCount++;

            return (T)dataToReturn;
        }
    }
}