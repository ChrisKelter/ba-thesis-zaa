using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using IdentityModel.OidcClient;
using WpfClient.Auth;

namespace WpfClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AuthClient _authClient;

        public MainWindow()
        {
            _authClient = new AuthClient(new OidcClientOptions
            {
                Authority = "https://localhost:44320",
                ClientId = "native",
                RedirectUri = "native.app://login",
                Scope = "openid offline_access",
                Browser = new AuthBrowser()
            });
            InitializeComponent();
        }

        private async void FormLoginButtonClick(object sender, EventArgs e)
        {
            try
            {
                FormLoginButton.IsEnabled = false;
                await Console.Out.WriteLineAsync("starting form login");
                await _authClient.FormLogin();
                await DisplayTokens();
            }
            catch (SecurityException exception)
            {
                await Console.Out.WriteLineAsync(exception.Message);
                TextBox.Text = exception.Message;
            }
            finally
            {
                FormLoginButton.IsEnabled = true;
            }
        }

        private async void WinAuthButtonClick(object sender, EventArgs e)
        {
            try
            {
                WinAuthLoginButton.IsEnabled = false;
                await Console.Out.WriteLineAsync("starting windows auth login");
                await _authClient.WindowsAuthLogin();
                await DisplayTokens();
            }
            catch (SecurityException exception)
            {
                await Console.Out.WriteLineAsync(exception.Message);
                TextBox.Text = exception.Message;
            }
            finally
            {
                WinAuthLoginButton.IsEnabled = true;
            }
        }

        private async Task DisplayTokens()
        {
            var accessToken = await _authClient.GetAccessToken();
            var identityToken = await _authClient.GetIdentityToken();
            await Console.Out.WriteLineAsync($"access token is {accessToken}");
            TextBox.Text = $@"
Access Token:
{accessToken}

Identity Token:
{identityToken}";
        }
        
        
        
    }
}



