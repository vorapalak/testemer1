using Newtonsoft.Json;
using System.Text;

namespace Mas.Common.Core.Extensions
{
    public static class ObjectToFileExtensions
    {

        /// <summary>
        /// Serializes the given object to JSON and saves it to the specified file path.
        /// Creates the directory if it does not exist.
        /// </summary>
        /// <typeparam name="T">The object type.</typeparam>
        /// <param name="obj">The object to serialize.</param>
        /// <param name="path">Destination file path.</param>
        /// <param name="overwrite">If false and the file exists, throws an <see cref="IOException"/>.</param>
        public static void SaveToFile<T>(this T obj, string path, bool overwrite = true)
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonConvert.SerializeObject(obj);
            json.SaveToFile(path, overwrite);
        }

        public static void SaveToFile(this string str, string path, bool overwrite = true)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (!overwrite && File.Exists(path))
            {
                throw new IOException($"File already exists: {path}");
            }
            File.WriteAllText(path, str, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
