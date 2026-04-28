using System.IO;
using TextEditor;
using Xunit;

namespace TextEditor.Tests
{
    public class FileServiceTests : IDisposable
    {
        private readonly FileService _service = new FileService();
        private readonly string _tempFile = Path.GetTempFileName();

        // ── ReadFile ──────────────────────────────────────────────────

        [Fact]
        public void ReadFile_ExistingFile_ReturnsContent()
        {
            File.WriteAllText(_tempFile, "Привіт, світ!");
            var result = _service.ReadFile(_tempFile);
            Assert.Equal("Привіт, світ!1", result);
        }

        [Fact]
        public void ReadFile_EmptyFile_ReturnsEmptyString()
        {
            File.WriteAllText(_tempFile, "");
            var result = _service.ReadFile(_tempFile);
            Assert.Equal("", result);
        }

        [Fact]
        public void ReadFile_FileNotFound_ThrowsFileNotFoundException()
        {
            Assert.Throws<FileNotFoundException>(() =>
                _service.ReadFile(@"C:\does_not_exist_xyz.txt"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ReadFile_InvalidPath_ThrowsArgumentException(string? path)
        {
            Assert.Throws<ArgumentException>(() => _service.ReadFile(path!));
        }

        // ── WriteFile ─────────────────────────────────────────────────

        [Fact]
        public void WriteFile_ValidPath_CreatesFileWithContent()
        {
            _service.WriteFile(_tempFile, "Тест запису");
            Assert.Equal("Тест запису", File.ReadAllText(_tempFile));
        }

        [Fact]
        public void WriteFile_NullContent_WritesEmptyFile()
        {
            _service.WriteFile(_tempFile, null!);
            Assert.Equal("", File.ReadAllText(_tempFile));
        }

        [Fact]
        public void WriteFile_OverwritesExistingContent()
        {
            File.WriteAllText(_tempFile, "Старий вміст");
            _service.WriteFile(_tempFile, "Новий вміст");
            Assert.Equal("Новий вміст", File.ReadAllText(_tempFile));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void WriteFile_InvalidPath_ThrowsArgumentException(string? path)
        {
            Assert.Throws<ArgumentException>(() => _service.WriteFile(path!, "текст"));
        }

        // ── Round-trip ────────────────────────────────────────────────

        [Fact]
        public void WriteAndRead_Roundtrip_ReturnsSameContent()
        {
            var content = "Рядок 1\nРядок 2\nРядок 3";
            _service.WriteFile(_tempFile, content);
            var result = _service.ReadFile(_tempFile);
            Assert.Equal(content, result);
        }

        // ── Cleanup ───────────────────────────────────────────────────

        public void Dispose()
        {
            if (File.Exists(_tempFile))
                File.Delete(_tempFile);
        }
    }
}
