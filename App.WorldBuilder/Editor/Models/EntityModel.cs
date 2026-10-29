namespace App.WorldEditor.Editor.Models
{
    public struct EntityModel(int id, List<string> components)
    {
        public int Id = id;
        public List<string> Components = components;
    }
}