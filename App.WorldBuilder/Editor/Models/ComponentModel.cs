namespace App.WorldEditor.Editor.Models
{
    public struct ComponentModel(string name, Type type, List<FieldModel> fields)
    {
        public string Name = name;
        public Type Type = type;
        public List<FieldModel> Fields = fields;
    }
}