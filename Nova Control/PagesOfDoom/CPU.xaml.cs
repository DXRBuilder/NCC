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
using LibreHardwareMonitor.Hardware;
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

        Loaded += async (_, _) => await DCPU();

    }

    private async Task DCPU()
    {
       var CPUtitle = await Task.Run(() => 
       { 
           var yopc = new Computer
           {
               IsCpuEnabled = true
           };

           yopc.Open();

           try
           {
               foreach (var hardware in yopc.Hardware)
               {
                   if (hardware.HardwareType == HardwareType.Cpu)
                   {
                       return hardware.Name;
                   }
               }

               return "CPU Unrecognized.";
           }
           finally
           {
               yopc.Close();
           }
       });

        CPU_Name.Text = $"Processor: {CPUtitle}";

    }
    
}
