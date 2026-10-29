namespace App.WorldEditor.Editor.Models
{
    public struct FieldModel(string name, Type type, string value)
    {
        public string Name = name;
        public Type Type = type;
        public string Value = value;
    }
}