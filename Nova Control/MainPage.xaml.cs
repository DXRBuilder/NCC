using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Nova_Control
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// Add your UI logic, event handlers, and data binding here.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {

            
            InitializeComponent();
            ContentFrame.Navigate(typeof(PagesOfDoom.Welcome));

            // TODO: Add your initialization logic here.
        }
        private void ResourceMonitor_Click(object sender, RoutedEventArgs e)
        {
            //WelcomeOpening.Text = "Resource Monitor";
            //WelcomeSub.Visibility = Visibility.Collapsed;
        }

        private void SystemLighting_Click(object sender, RoutedEventArgs e)
        {
            //WelcomeOpening.Text = "System Lighting";
            //WelcomeSub.Visibility = Visibility.Collapsed;
        }

        private void GameLauncher_Click(object sender, RoutedEventArgs e)
        {
            //WelcomeOpening.Text = "Game Launcher";
            //WelcomeSub.Visibility = Visibility.Collapsed;
        }

        private void MusicPlayer_Click(object sender, RoutedEventArgs e)
        {
            //WelcomeOpening.Text = "Music Player";
            //WelcomeSub.Visibility = Visibility.Collapsed;
        }

        private void ResourceMonitor2_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(PagesOfDoom.ResourceMonitor));
        }
    }
}
