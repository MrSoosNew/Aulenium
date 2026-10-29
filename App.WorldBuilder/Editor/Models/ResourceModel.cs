namespace App.WorldEditor.Editor.Models
{
    public struct ResourceModel(string name, string type, string path)
    {
        public string Name = name;
        public string Type = type;
        public string Path = path;
    }
}