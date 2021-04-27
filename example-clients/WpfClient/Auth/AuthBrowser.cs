using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using IdentityModel.OidcClient.Browser;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using static IdentityModel.OidcClient.Browser.BrowserResultType;

namespace WpfClient.Auth
{
    public class AuthBrowser : IBrowser
    {
        public async Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancel = default)
        {
            var source = new TaskCompletionSource<BrowserResult>();
            cancel.Register(() => source.TrySetCanceled(cancel));

            var webView = new WebView2();


            var window = new Window
            {
                Name = "WebAuthentication",
                Title = "Logging In",
                Width = 480,
                Height = 480,
            };

            // when the user closes the webview window we return with the UserCancel result
            window.Closed += (_, _) => source.TrySetResult(new BrowserResult {ResultType = UserCancel});

            // the window must be 'shown' for the webview to be initialized.
            // In windows auth we dont' want a ui initially so we minimize it and hide it from taskbar
            if (options.DisplayMode == DisplayMode.Hidden)
            {
                window.ShowInTaskbar = false;
                window.WindowState = WindowState.Minimized;
            }
            
            window.Content = webView;
            window.Show();

            // The webview needs a folder where it can write its cache and other temporary files
            var userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WpfClient");
            var environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await webView.EnsureCoreWebView2Async(environment);

            // when a navigation to another url starts we check if is the redirect url
            webView.NavigationStarting += (_, args) =>
            {
                if (args.Uri.StartsWith(options.EndUrl, StringComparison.OrdinalIgnoreCase))
                {
                    args.Cancel = true;
                    source.SetResult(new BrowserResult {ResultType = Success, Response = args.Uri});
                }
            };

            // set the initial url the webview loads
            webView.Source = new Uri(options.StartUrl);

            // with windows auth no ui is needed. we give it timeout and only show the ui if it's necessary
            var timeout = TimeSpan.FromSeconds(1);
            if (options.DisplayMode == DisplayMode.Hidden)
            {
                await Task.Delay(timeout, cancel);
                if (source.Task.IsCompleted)
                {
                    window.Close();
                    return source.Task.Result;
                }
                window.ShowInTaskbar = true;
                window.WindowState = WindowState.Normal;
            }

            var result = await source.Task;
            window.Close();
            return result;
        }
    }
}