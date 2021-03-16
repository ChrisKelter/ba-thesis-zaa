using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using IdentityModel.OidcClient.Browser;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using static IdentityModel.OidcClient.Browser.BrowserResultType;

namespace WinFormsClient.Auth
{
    public class AuthBrowser : IBrowser
    {
        public async Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancel = default)
        {
            var result = new BrowserResult {ResultType = UserCancel};
            var webView = new WebView2 {Dock = DockStyle.Fill};
            
            // TODO: maybe find a better option without need for semaphore
            var semaphore = new SemaphoreSlim(0, 1);

            // The webview needs a folder where it can write its cache and other temporary files
            var userDataFolder =
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "WinFormsClient");
            var environment = CoreWebView2Environment.CreateAsync(null, userDataFolder).Result;
            await webView.EnsureCoreWebView2Async(environment);

            // when a navigation to another url starts we check if is the redirect url
            webView.CoreWebView2.NavigationStarting += (_, args) =>
            {
                if (args.Uri.StartsWith(options.EndUrl,StringComparison.OrdinalIgnoreCase))
                {
                    result = new BrowserResult{ResultType = Success, Response = args.Uri};
                    semaphore.Release();
                }
            };
            
            // set the initial url the webview loads
            webView.Source = new Uri(options.StartUrl);

            // with windows auth no ui is needed. we give it timeout and only show the ui if it's necessary
            var timeout = TimeSpan.FromSeconds(1);
            if (options.DisplayMode == DisplayMode.Hidden && await semaphore.WaitAsync(timeout, cancel))
            {
                return result;
            }

            // create form window where the webview will be visible
            using var form = new Form
            {
                Name = "WebAuthentication",
                Text = "Logging In",
                Width = 480,
                Height = 480,
            };
            
            // when the user closes the webview window we return with the UserCancel result
            form.FormClosed += (_,_) => semaphore.Release();

            form.Controls.Add(webView);
            form.Show();

            await semaphore.WaitAsync(cancel);
            form.Hide();
            
            return result;
        }
    }
}