using System.Diagnostics;
using System.Net;
using System.Security.Authentication;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;
using Firebase.Auth;
using Google.Cloud.Firestore;
using IgdrasilEditorLite.Tools;
using IgdrasilEditorLite.Tools.Utils;
using IgdrasilEditorLite.Views.Windows;
using Microsoft.Web.WebView2.Wpf;
using WebSocketSharp;

namespace IgdrasilEditorLite.Views.Pages;

public partial class AuthPage : Page
{
    public AuthPage()
    {
        InitializeComponent();
    }

    private async void Auth(object sender, RoutedEventArgs e)
    {
        try
        {
            await FirebaseUtils.LogInByEmail(Email.Text, Password.Password);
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
            await FirebaseUtils.LogInByGithub(RedirectDelegate);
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
        var licenses = FirebaseUtils.Database.Collection($"users/{FirebaseUtils.User.Uid}/licenses");
        var documents = licenses.ListDocumentsAsync();

        var max = double.MinValue;
        var type = "";
        await documents.ForEachAsync(reference =>
        {
            var task = reference.GetSnapshotAsync();
            task.Wait();
            if (task.IsFaulted) throw task.Exception;
            if (task.IsCanceled) return;
            var license = task.Result.ConvertTo<License>();
            var time = license.Activated.ToDateTime().Add(TimeSpan.FromDays(license.ExpiresAfter));
            var delta = time.Subtract(DateTime.Now).TotalDays;
            if (delta <= max) return;
            max = delta;
            type = license.Type;
        });

        switch (max)
        {
            case <= 0:
                MessageBox.Show(
                    type.IsNullOrEmpty() ? "License not found!" : $"Your {type} license is expired!",
                    "Licensing service", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            case <= 7:
                MessageBox.Show($"Your {type} license will expire soon...", "Licensing service", MessageBoxButton.OK, MessageBoxImage.Error);
                break;
        }
        return true;
    }
    
    [FirestoreData]
    private class License
    {
        public License() { }

        public License(string type, Timestamp activated, double expiresAfter)
        {
            Type = type;
            Activated = activated;
            ExpiresAfter = expiresAfter;
        }

        [FirestoreProperty]
        public string Type { get; private set; }
        [FirestoreProperty]
        public Timestamp Activated { get; private set; }
        [FirestoreProperty]
        public double ExpiresAfter { get; private set; }
    }
}