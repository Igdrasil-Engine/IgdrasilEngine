using System.Security.Authentication;
using System.Windows.Controls;
using System.Windows.Input;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database.Query;
using Google.Cloud.Firestore;
using IgdrasilEditorLite.Views.Windows;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Firebase;
using IgdrasilEngineEditorUtilities.Tools.Utils;
using Microsoft.Web.WebView2.Wpf;
using Newtonsoft.Json;
using WebSocketSharp;

namespace IgdrasilEditorLite.Views.Pages;

public partial class AuthPage : Page
{
    private const string ApiKey = "AIzaSyBfZ3x3jURzEvfixidFr1bIPhxPNh6sgR8";
    private const string AuthDomain = "igdrasilengine.firebaseapp.com";
    private const string BucketDomain = "igdrasilengine.appspot.com";
    private const string DatabaseDomain = "https://igdrasilengine-default-rtdb.firebaseio.com";
    public AuthPage()
    {
        InitializeComponent();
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
            NavigationService?.Navigate(new HomePage());
            (Window.GetWindow(this) as MainWindow)?.ViewModel.ShowHome();
        }
        catch (FirebaseAuthException ex)
        {
            MessageBox.Show(ex.Reason.ToString().SplitCamelCase(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (AuthenticationException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
            NavigationService?.Navigate(new HomePage());
            (Window.GetWindow(this) as MainWindow)?.ViewModel.ShowHome();
        }
        catch (FirebaseAuthException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (AuthenticationException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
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

    private async Task<bool> CheckUserLicense()
    {
        var licenses = await FirebaseUtils.Database
            .Child($"users/{FirebaseUtils.User.Uid}/licenses").OnceAsync<License>();
        
        var max = double.MinValue;
        var type = "";
        foreach (var license in licenses)
        {
            Console.WriteLine($@"License: {license.Object.Id} Hash: {Hash.GenerateSha256(JsonUtils.Serialize(license.Object))}");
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
                    type.IsNullOrEmpty() ? "License not found!" : $"Your {type} license is expired!",
                    "Licensing service", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            case <= 7:
                MessageBox.Show($"Your {type} license will expire soon...", 
                    "Licensing service", MessageBoxButton.OK, MessageBoxImage.Error);
                break;
        }
        return true;
    }
}