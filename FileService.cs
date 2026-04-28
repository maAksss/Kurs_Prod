using System.IO;
using System.Text;

namespace TextEditor
{
    /// <summary>
    /// Сервіс для читання та запису текстових файлів.
    /// </summary>
    public class FileService
    {
        public virtual string ReadFile(string path)
        {
            ValidatePath(path);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл не знайдено: {path}");

            return File.ReadAllText(path, Encoding.UTF8);
        }

        /// <summary>Записує текст у файл (перезаписує існуючий).</summary>
        /// <exception cref="ArgumentException">Порожній або null шлях.</exception>
        /// <exception cref="IOException">Помилка вводу-виводу.</exception>
        public virtual void WriteFile(string path, string content)
        {
            ValidatePath(path);
            File.WriteAllText(path, content ?? string.Empty, Encoding.UTF8);
        }

        private static void ValidatePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(path));
        }
    }
}
