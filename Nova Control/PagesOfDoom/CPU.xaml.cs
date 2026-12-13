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
using System.Management;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Nova_Control.PagesOfDoom;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class CPU : Page
{
    public CPU()
    {
        InitializeComponent();
        Loaded += async (_, _) => await GetCPUInfo();

    }

    //private readonly
    //    System.Diagnostics.PerformanceCounter cpuperf = new("Processor Information", "% Processor Performance", "_Total");

    private async Task GetCPUInfo()
    {
        var info = await Task.Run(() =>
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed, LoadPercentage FROM Win32_Processor");

            using var results = searcher.Get();

            foreach (ManagementObject cpu in results)
            {
                using (cpu)
                {
                    return (
                        Name: cpu["Name"].ToString(),
                        Cores: cpu["NumberOfCores"].ToString(),
                        Threads: cpu["NumberOfLogicalProcessors"].ToString(),
                        MaxSpeed: Convert.ToDouble(cpu["MaxClockSpeed"]),
                        Usage: cpu["LoadPercentage"].ToString()
                    );
                }
            }

            throw new InvalidOperationException("CPU not found.");
        });

        CPU_Name.Text = $"Processor: {info.Name}";
        CT_Count.Text = $"Core/Thread Count: {info.Cores}/{info.Threads}";
        Max_Clock.Text = $"Max Clock Speed: {info.MaxSpeed} MHz";
        Util.Text = $"Utilization: {info.Usage}%";
        Speed.Text = "Current Clock Speed: Unavailable";
    }

    
    
}
