using System.Collections.Concurrent;
using System.ComponentModel;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace App.WorldEditor.Editor.Parsers
{
    public static class TypeParser
    {
        private static readonly ConcurrentDictionary<Type, Func<string, object?>?> parsableCache = new();
        private static readonly ConcurrentDictionary<Type, TypeConverter?> converterCache = new();

        public static string Format(object? value)
        {
            if (value == null) return "-";

            return value switch
            {
                IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? "-"
            };
        }

        public static bool TryParse(string text, Type targetType, out object? result)
        {
            result = null;

            if (string.IsNullOrEmpty(text))
                return !targetType.IsValueType;

            if (TryParseWithIParsable(text, targetType, out result))
                return true;

            if (TryParseWithTypeConverter(text, targetType, out result))
                return true;

            return false;
        }

        private static bool TryParseWithIParsable(string text, Type targetType, out object? result)
        {
            result = null;

            var parser = parsableCache.GetOrAdd(targetType, static type =>
            {
                var parseableInterface = type.GetInterfaces()
                    .FirstOrDefault(i => i.IsGenericType &&
                                         i.GetGenericTypeDefinition() == typeof(IParsable<>));

                if (parseableInterface == null)
                    return null;

                var tryParseMethod = type.GetMethod(
                    "TryParse",
                    BindingFlags.Public | BindingFlags.Static,
                    null,
                    [typeof(string), typeof(IFormatProvider), type.MakeByRefType()],
                    null);

                if (tryParseMethod == null)
                    return null;

                return CreateFastParser(type, tryParseMethod);
            });

            if (parser == null)
                return false;

            try
            {
                result = parser(text);
                return result != null;
            }
            catch
            {
                return false;
            }
        }

        private static Func<string, object?> CreateFastParser(Type type, MethodInfo tryParseMethod)
        {
            var textParam = Expression.Parameter(typeof(string), "text");
            var resultVar = Expression.Variable(type, "result");

            var providerConst = Expression.Constant(CultureInfo.InvariantCulture, typeof(IFormatProvider));
            var assignDefault = Expression.Assign(resultVar, Expression.Default(type));
            var callTryParse = Expression.Call(tryParseMethod, textParam, providerConst, resultVar);

            var boxedResult = Expression.Convert(resultVar, typeof(object));
            var nullConst = Expression.Constant(null, typeof(object));
            var conditional = Expression.Condition(callTryParse, boxedResult, nullConst);
            var block = Expression.Block([resultVar], assignDefault, conditional);

            return Expression.Lambda<Func<string, object?>>(block, textParam).Compile();
        }

        private static bool TryParseWithTypeConverter(string text, Type targetType, out object? result)
        {
            result = null;

            var converter = converterCache.GetOrAdd(targetType, static type =>
            {
                var converter = TypeDescriptor.GetConverter(type);
                return converter.CanConvertFrom(typeof(string)) ? converter : null;
            });

            if (converter == null)
                return false;

            try
            {
                result = converter.ConvertFromInvariantString(text);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}