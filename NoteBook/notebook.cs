// notebook.cs — ПОЛНЫЙ ИСПРАВЛЕННЫЙ ФАЙЛ
using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using NoteBook.NB;

namespace NoteBook
{
    public partial class notebook : Form
    {
        private readonly NotebookService _service;
        private readonly string _buildPath;

        public notebook()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.KeyPreview = true;
            this.KeyDown += Notebook_KeyDown;

            _buildPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "build");
            _service = CreateService();
            InitializeWebViewAsync();
        }

        private NotebookService CreateService()
        {
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Notebook_Data");
            Directory.CreateDirectory(dataDir);
            var repo = new NotebookRepository(Path.Combine(dataDir, "contacts.bin"));
            return new NotebookService(repo);
        }

        private void Notebook_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
                this.Close();
        }

        private async void InitializeWebViewAsync()
        {
            try
            {
                if (!Directory.Exists(_buildPath))
                {
                    MessageBox.Show($"Папка build не найдена:\n{_buildPath}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string userData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebView2_Data");
                var env = await CoreWebView2Environment.CreateAsync(null, userData);
                await webView21.EnsureCoreWebView2Async(env);

                webView21.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "notebook.app",
                    _buildPath,
                    CoreWebView2HostResourceAccessKind.Allow
                );

                webView21.CoreWebView2.WebMessageReceived += WebView21_WebMessageReceived;
                webView21.CoreWebView2.Navigate("https://notebook.app/index.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка WebView2:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WebView21_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string raw = e.TryGetWebMessageAsString();

            try
            {
                var cmd = JsonSerializer.Deserialize<FrontendCommand>(raw, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (cmd == null) return;

                object? resp = cmd.Type switch
                {
                    "getContacts" => new { success = true, contacts = _service.GetAll() },
                    "addContact" => HandleAddContact(cmd),
                    "updateContact" => HandleUpdateContact(cmd),
                    "deleteContact" => HandleDeleteContact(cmd),
                    "searchContacts" => new { success = true, contacts = _service.Search(cmd.Query ?? "") },
                    _ => new { success = false, message = $"Неизвестная команда: {cmd.Type}" }
                };

                string json = JsonSerializer.Serialize(resp, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                this.Invoke(() =>
                {
                    webView21.CoreWebView2.PostWebMessageAsString(json);
                });
            }
            catch (Exception ex)
            {
                this.Invoke(() =>
                {
                    webView21.CoreWebView2.PostWebMessageAsString(JsonSerializer.Serialize(new
                    {
                        success = false,
                        message = "Ошибка сервера: " + ex.Message
                    }));
                });
            }
        }

        private object HandleAddContact(FrontendCommand cmd)
        {
            if (cmd.Contact == null)
                return new { success = false, message = "Контакт не передан" };

            try
            {
                var added = _service.Add(cmd.Contact);
                return new { success = true, contact = added };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private object HandleUpdateContact(FrontendCommand cmd)
        {
            if (string.IsNullOrEmpty(cmd.Id) || cmd.Contact == null)
                return new { success = false, message = "Не передан ID или контакт" };

            var updated = _service.Update(cmd.Id, cmd.Contact);
            return updated != null
                ? new { success = true, contact = updated }
                : new { success = false, message = "Контакт не найден" };
        }

        private object HandleDeleteContact(FrontendCommand cmd)
        {
            if (string.IsNullOrEmpty(cmd.Id))
                return new { success = false, message = "Не передан ID" };

            bool ok = _service.Delete(cmd.Id);
            return new { success = ok, message = ok ? "Контакт удалён" : "Контакт не найден" };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }
    }

    public class FrontendCommand
    {
        public string Type { get; set; } = string.Empty;
        public string? Id { get; set; }
        public string? Query { get; set; }
        public Contact? Contact { get; set; }
    }
}