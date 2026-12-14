using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Nova_Control.PagesOfDoom;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ResourceMonitor : Page
{
    public ResourceMonitor()
    {
        InitializeComponent();
    }

    private void NavigateTo(Type page)
    {
        ResourcesMonitor.Navigate(page);

        Generic_stuff.Visibility = Visibility.Collapsed;
    }
    private void CPU_Thonk(object sender, RoutedEventArgs e)
    {
        NavigateTo(typeof(CPU));
    }

    private void GPU_Thonk(object sender, RoutedEventArgs e)
    {
        NavigateTo(typeof(GPU));
    }

    private void Ram_Thonk(object sender, RoutedEventArgs e)
    {
        NavigateTo(typeof(Memory));
    }

    private void Nvme_Thonk(object sender, RoutedEventArgs e)
    {
        NavigateTo(typeof(Storage));
    }

    private void Wife_Thonk(object sender, RoutedEventArgs e)
    {
        NavigateTo(typeof(Network));
    }
}
