using System.Windows;
using Microsoft.Win32;

namespace TextEditor
{
    public partial class MainWindow : Window
    {
        private readonly FileService _fileService = new FileService();
        private string? _currentFilePath;
        private bool _isModified;

        public MainWindow()
        {
            InitializeComponent();
        }

        // ── відкрити файл ──────────────────────────────────────────────
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            if (!ConfirmDiscardChanges()) return;

            var dialog = new OpenFileDialog
            {
                Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                TextArea.Text = _fileService.ReadFile(dialog.FileName);
                _currentFilePath = dialog.FileName;
                SetModified(false);
                SetStatus($"Відкрито: {dialog.FileName}");
            }
            catch (Exception ex)
            {
                ShowError("Помилка відкриття файлу", ex.Message);
            }
        }

        // ── зберегти ──────────────────────────────────────────────────
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFilePath == null) SaveAs_Click(sender, e);
            else SaveToPath(_currentFilePath);
        }

        // ── зберегти як ───────────────────────────────────────────────
        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
                DefaultExt = "txt"
            };

            if (dialog.ShowDialog() != true) return;
            SaveToPath(dialog.FileName);
        }

        // ── очистити ──────────────────────────────────────────────────
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (!ConfirmDiscardChanges()) return;
            TextArea.Clear();
            _currentFilePath = null;
            SetModified(false);
            SetStatus("Готово");
        }

        // ── вийти ─────────────────────────────────────────────────────
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // ── зміна тексту ──────────────────────────────────────────────
        private void TextArea_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            SetModified(true);
        }

        // ── захист вікна від закриття без збереження ──────────────────
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!ConfirmDiscardChanges()) e.Cancel = true;
            base.OnClosing(e);
        }

        // ── допоміжні методи ──────────────────────────────────────────
        private void SaveToPath(string path)
        {
            try
            {
                _fileService.WriteFile(path, TextArea.Text);
                _currentFilePath = path;
                SetModified(false);
                SetStatus($"Збережено: {path}");
            }
            catch (Exception ex)
            {
                ShowError("Помилка збереження", ex.Message);
            }
        }

        private bool ConfirmDiscardChanges()
        {
            if (!_isModified) return true;

            var result = MessageBox.Show(
                "Є незбережені зміни. Продовжити?",
                "Підтвердження",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }

        private void SetModified(bool value)
        {
            _isModified = value;
            ModifiedText.Text = value ? "● Змінено" : string.Empty;
        }

        private void SetStatus(string message) => StatusText.Text = message;

        private static void ShowError(string title, string message) =>
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
