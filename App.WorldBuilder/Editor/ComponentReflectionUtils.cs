using System.Reflection;
using App.WorldEditor.Editor.Models;
using App.WorldEditor.Editor.Parsers;

namespace App.WorldEditor.Editor
{
    public static class ComponentReflectionUtils
    {
        public static List<FieldModel> GetFields(Type componentType, object componentData)
        {
            var fields = new List<FieldModel>();

            var properties = componentType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                if (!property.CanRead || !property.CanWrite)
                    continue;

                var value = property.GetValue(componentData);
                fields.Add(new FieldModel(property.Name, property.PropertyType, TypeParser.Format(value)));
            }

            var fieldInfos = componentType.GetFields(BindingFlags.Public | BindingFlags.Instance);
            foreach (var field in fieldInfos)
            {
                if (properties.Any(p => p.Name == field.Name))
                    continue;

                var value = field.GetValue(componentData);
                fields.Add(new FieldModel(field.Name, field.FieldType, TypeParser.Format(value)));
            }

            return fields;
        }

        public static bool TrySetValue(object component, string fieldName, string stringValue)
        {
            var componentType = component.GetType();

            var property = componentType.GetProperty(fieldName, BindingFlags.Public | BindingFlags.Instance);
            if (property != null && property.CanWrite)
            {
                if (TypeParser.TryParse(stringValue, property.PropertyType, out var parsed))
                {
                    property.SetValue(component, parsed);
                    return true;
                }
                return false;
            }

            var field = componentType.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
            {
                if (TypeParser.TryParse(stringValue, field.FieldType, out var parsed))
                {
                    field.SetValue(component, parsed);
                    return true;
                }
                return false;
            }

            return false;
        }
    }
}