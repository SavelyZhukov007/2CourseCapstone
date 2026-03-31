using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MultiAppSuite.Core.ATM;

namespace BankMachine
{
    public partial class ATM : Form
    {
        private readonly AtmService _atmService;
        private readonly string _buildPath;
        private HttpListener? _httpServer;

        public ATM(int width = 1280, int height = 800)
        {
            InitializeComponent();
            this.ClientSize = new Size(width, height);    
            this.MinimumSize = new Size(800, 600);       
            this.MaximumSize = new Size(1920, 1080);      

            _buildPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "build");
            _atmService = CreateAtmService();
            InitializeWebViewAsync();
        }

        private static AtmService CreateAtmService()
        {
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ATM_Data");
            Directory.CreateDirectory(dataDir);

            var accounts = new AccountRepository(
                Path.Combine(dataDir, "accounts.dat"),
                Path.Combine(dataDir, "accounts.index"));

            var transactions = new TransactionRepository(Path.Combine(dataDir, "transactions.dat"));
            var logger = new OperationLogger(Path.Combine(dataDir, "operations.log"));

            return new AtmService(accounts, transactions, logger);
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

                // Запускаем встроенный HTTP-сервер (аналог npx serve -s)
                StartEmbeddedServer();

                // Инициализируем WebView2
                string userData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebView2_Data");
                var env = await CoreWebView2Environment.CreateAsync(null, userData);
                await webView21.EnsureCoreWebView2Async(env);

                webView21.CoreWebView2.WebMessageReceived += WebView21_WebMessageReceived;

                webView21.CoreWebView2.Navigate("http://localhost:5000/");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartEmbeddedServer()
        {
            _httpServer?.Stop();
            _httpServer = new HttpListener();
            _httpServer.Prefixes.Add("http://localhost:5000/");
            _httpServer.Start();

            Task.Run(async () =>
            {
                while (_httpServer.IsListening)
                {
                    var context = await _httpServer.GetContextAsync();
                    await ProcessRequest(context);
                }
            });
        }

        private async Task ProcessRequest(HttpListenerContext context)
        {
            string path = context.Request.Url?.AbsolutePath.TrimStart('/') ?? "index.html";
            if (string.IsNullOrEmpty(path) || path == "/") path = "index.html";

            string fullPath = Path.Combine(_buildPath, path.Replace('/', Path.DirectorySeparatorChar));

            if (!File.Exists(fullPath))
                fullPath = Path.Combine(_buildPath, "index.html"); // SPA fallback

            if (File.Exists(fullPath))
            {
                string mime = GetMimeType(fullPath);
                context.Response.ContentType = mime;
                using var fs = File.OpenRead(fullPath);
                await fs.CopyToAsync(context.Response.OutputStream);
            }
            else
            {
                context.Response.StatusCode = 404;
            }

            context.Response.Close();
        }

        private static string GetMimeType(string file)
        {
            string ext = Path.GetExtension(file).ToLowerInvariant();
            return ext switch
            {
                ".html" => "text/html; charset=utf-8",
                ".js" => "application/javascript",
                ".css" => "text/css",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".ico" => "image/x-icon",
                _ => "application/octet-stream"
            };
        }

        private void WebView21_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string raw = e.TryGetWebMessageAsString();

            try
            {
                var cmd = JsonSerializer.Deserialize<FrontendCommand>(raw);
                if (cmd == null) return;

                object? resp = cmd.Type switch
                {
                    "authenticate" => HandleAuthenticate(cmd),
                    "getBalance" => HandleGetBalance(cmd),
                    "withdraw" => HandleWithdraw(cmd),
                    "transfer" => HandleTransfer(cmd),
                    "getHistory" => HandleGetHistory(cmd),
                    _ => new { success = false, message = "Неизвестная команда" }
                };

                webView21.CoreWebView2.PostWebMessageAsString(JsonSerializer.Serialize(resp));
            }
            catch (Exception ex)
            {
                webView21.CoreWebView2.PostWebMessageAsString(JsonSerializer.Serialize(new
                {
                    success = false,
                    message = "Ошибка сервера: " + ex.Message
                }));
            }
        }

        // ==================== ПОЛНЫЕ ОБРАБОТЧИКИ ====================
        private object HandleAuthenticate(FrontendCommand cmd)
        {
            var r = _atmService.Authenticate(cmd.CardNumber ?? "", cmd.Pin ?? "");
            return new
            {
                success = r.Success,
                message = r.Message,
                account = r.Account != null ? new { cardNumber = r.Account.CardNumber, ownerName = r.Account.OwnerName, balance = r.Account.Balance } : null
            };
        }

        private object HandleGetBalance(FrontendCommand cmd)
        {
            try
            {
                decimal b = _atmService.GetBalance(cmd.CardNumber ?? "");
                return new { success = true, balance = b };
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }

        private object HandleWithdraw(FrontendCommand cmd)
        {
            var r = _atmService.Withdraw(cmd.CardNumber ?? "", cmd.Amount);
            return new { success = r.Success, message = r.Message, balance = r.Balance };
        }

        private object HandleTransfer(FrontendCommand cmd)
        {
            var r = _atmService.Transfer(cmd.CardNumber ?? "", cmd.TargetCardNumber ?? "", cmd.Amount);
            return new { success = r.Success, message = r.Message, balance = r.Balance };
        }

        private object HandleGetHistory(FrontendCommand cmd)
        {
            var list = _atmService.GetRecentTransactions(cmd.CardNumber ?? "");
            return new { success = true, transactions = list };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _httpServer?.Stop();
            base.OnFormClosing(e);
        }
    }

    public class FrontendCommand
    {
        public string Type { get; set; } = string.Empty;
        public string? CardNumber { get; set; }
        public string? Pin { get; set; }
        public decimal Amount { get; set; }
        public string? TargetCardNumber { get; set; }
    }
}