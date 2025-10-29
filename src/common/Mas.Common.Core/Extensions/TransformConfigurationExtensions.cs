using Mas.Common.Core.Interface;
using System.Reflection;

namespace Mas.Common.Core.Extensions
{
    public static class TransformConfigurationExtension
    {
        public static void TransformConfiguration(this object options, IKeyVaultSecrets configProvider, string[] ignoreStringList)
        {
            if (ignoreStringList == null)
            {
                ignoreStringList = Array.Empty<string>();
            }

            if (options == null || configProvider == null)
            {
                return;
            }
            PropertyInfo[]? properties = null;
            if (!options.GetType().IsArray)
            {
                properties = options.GetType().GetProperties();
                if (properties == null || !properties.Any())
                {
                    return;
                }
                SetConfigurationProperties(options, configProvider, ignoreStringList, properties);
            }
            else
            {
                foreach (var item in (object[])options)
                {
                    properties = item.GetType().GetProperties();
                    if (properties == null || !properties.Any())
                    {
                        return;
                    }
                    SetConfigurationProperties(item, configProvider, ignoreStringList, properties);
                }
            }
        }

        private static void SetConfigurationProperties(object options, IKeyVaultSecrets configProvider, string[] ignoreStringList, PropertyInfo[] properties)
        {
            foreach (var item in properties)
            {
                var propName = item.Name;
                PropertyInfo? prop = options.GetType().GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
                if (null != prop && prop.CanWrite)
                {
                    Transform(options, configProvider, ignoreStringList, item, prop);
                }
            }
        }

        private static void Transform(object options, IKeyVaultSecrets configProvider, string[] ignoreStringList, PropertyInfo item, PropertyInfo prop)
        {
            var value = item.GetValue(options)!;
            if (!IsPrimitiveType(item.PropertyType))
            {
                TransformConfiguration(value, configProvider, ignoreStringList);
            }
            else
            {
                if (IsTypeString(value) && !ignoreStringList.Contains(value.ToString()))
                {
                    prop.SetValue(options, configProvider.GetSecretValueTransform<string>(value.ToString()), null);
                }
            }
        }

        private static bool IsPrimitiveType(Type type)
        {
            if (type.IsPrimitive)
            {
                return true;
            }

            Type[] allowedTypes = { typeof(Guid), typeof(DateTime), typeof(string), typeof(string[]) };
            return allowedTypes.Contains(type);
        }

        private static bool IsTypeString(object obj)
        {
            return obj != null && obj.GetType().Equals(typeof(string));
        }
    }
}
