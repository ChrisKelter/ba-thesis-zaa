using System;
using System.Security;
using System.Threading.Tasks;
using System.Windows.Forms;
using IdentityModel.OidcClient;
using WinFormsClient.Auth;

namespace WinFormsClient
{
    public partial class Form1 : Form
    {
        private readonly AuthClient _authClient;

        public Form1()
        {
            _authClient = new AuthClient(new OidcClientOptions
            {
                Authority = "https://localhost:44320",
                ClientId = "native",
                RedirectUri = "native.app://login",
                Scope = "openid offline_access profile",
                Browser = new AuthBrowser()
            });
            InitializeComponent();
        }

        private async void FormLoginButtonClick(object sender, EventArgs e)
        {
            try
            {
                formLoginButton.Enabled = false;
                await Console.Out.WriteLineAsync("starting form login");
                await _authClient.FormLogin();
                await DisplayTokens();
            }

            catch(SecurityException ex)
            {
                DisplayFailedLogin();
            }

            finally
            {
                formLoginButton.Enabled = true;
            }
        }

        private async void WinAuthButtonClick(object sender, EventArgs e)
        {
            try
            {
                winAuthLoginButton.Enabled = false;
                await Console.Out.WriteLineAsync("starting windows auth login");
                await _authClient.WindowsAuthLogin();
                await DisplayTokens();
            }

            catch(SecurityException ex)
            {
                DisplayFailedLogin();
            }

            finally
            {
                winAuthLoginButton.Enabled = true;
            }
        }

        private async Task DisplayTokens()
        {
            var accessToken = await _authClient.GetAccessToken();
            var identityToken = await _authClient.GetIdentityToken();
            await Console.Out.WriteLineAsync($"access token is {accessToken}");
            access_token.Text = $@"{accessToken}";
            id_token.Text = $@"{identityToken}";
        }

        private void DisplayFailedLogin()
        {
            access_token.Text = @"login failed";
            id_token.Text = @"login failed";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}