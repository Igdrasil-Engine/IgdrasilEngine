using System.Security.Authentication;
using System.Windows.Forms;
using System.Windows.Input;
using Firebase.Auth;
using Firebase.Auth.Providers;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Firebase;
using Microsoft.Web.WebView2.Wpf;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Application = System.Windows.Application;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using MessageBox = System.Windows.Forms.MessageBox;

namespace IgdrasilAssetBundleEditor.Views.Dialogs
{
    public partial class AuthDialog
    {
        private const string ApiKey = "AIzaSyBfZ3x3jURzEvfixidFr1bIPhxPNh6sgR8";
        private const string AuthDomain = "igdrasilengine.firebaseapp.com";
        private const string BucketDomain = "igdrasilengine.appspot.com";
        private const string DatabaseDomain = "https://igdrasilengine-default-rtdb.firebaseio.com";

        public AuthDialog()
        {
            SystemThemeWatcher.Watch(this);

            InitializeComponent();
            TitleBar.Title = Title = "Auth";

            Console.WriteLine($@"Startup Time: {DateTime.UtcNow.ToBinary()}");
            FirebaseUtils.Initialize([
                new EmailProvider(),
                new GithubProvider()
            ], ApiKey, AuthDomain, DatabaseDomain, BucketDomain);
        }

        private async void Auth(object sender, RoutedEventArgs e)
        {
            try
            {
                await FirebaseUtils.LogInWithEmailAndPassword(Email.Text, Password.Password);
                if (!await CheckUserLicense())
                {
                    FirebaseUtils.SignOut();
                    return;
                }

                DialogResult = true;
                Close();
            }
            catch (FirebaseAuthException ex)
            {
                MessageBox.Show(ex.Reason.ToString().SplitCamelCase(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (AuthenticationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void AuthByGithub(object sender, MouseButtonEventArgs e)
        {
            try
            {
                await FirebaseUtils.LogInWithRedirect(FirebaseProviderType.Github, RedirectDelegate);
                if (!await CheckUserLicense())
                {
                    FirebaseUtils.SignOut();
                    return;
                }

                DialogResult = true;
                Close();
            }
            catch (FirebaseAuthException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (AuthenticationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnCancel(TitleBar sender, RoutedEventArgs args)
        {

            DialogResult = false;
            Close();
        }

        private Task<string> RedirectDelegate(string link)
        {
            var children = new UIElement[Root.Children.Count];
            Root.Children.CopyTo(children, 0);
            Root.Children.Clear();

            var browser = new WebView2
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Width = Root.ActualWidth,
                Height = Root.ActualHeight
            };
            browser.Source = new Uri(link);
            Root.Children.Add(browser);

            var task = new Task<string>(() =>
            {
                Root.Children.Clear();
                foreach (var element in children)
                    Root.Children.Add(element);
                return browser.Source.OriginalString;
            });
            browser.SourceChanged += (_, _) =>
            {
                if (browser.Source.OriginalString.Contains("github")) return;
                task.RunSynchronously();
            };
            return task;
        }

        private static async Task<bool> CheckUserLicense()
        {
            var licenses = await FirebaseUtils.Database
                .Child($"users/{FirebaseUtils.User.Uid}/licenses").OnceAsync<License>();

            var max = double.MinValue;
            var type = "";
            foreach (var license in licenses)
            {
                Console.WriteLine(
                    $"License: {license.Object.Id} Hash: {Hash.GenerateSha256(JsonUtils.Serialize(license.Object))}");
                if (license.Key != license.Object.Verifier())
                {
                    Console.WriteLine($@"License {license.Object.Id} verification error!");
                    continue;
                }

                var delta = license.Object.ExpirationDate.Subtract(DateTime.UtcNow).TotalDays;
                if (delta <= max) continue;
                max = delta;
                type = license.Object.Type;
            }

            switch (max)
            {
                case <= 0:
                    MessageBox.Show(
                        type is null or "" ? "License not found!" : $"Your {type} license is expired!",
                        "Licensing service", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                case <= 7:
                    MessageBox.Show($"Your {type} license will expire soon...",
                        "Licensing service", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

            return true;
        }
    }
}
