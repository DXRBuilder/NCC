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
                    hardware.Update();
                    float? temp = null;

                    foreach (var Limbs in hardware.Sensors)
                    {
                            if (Limbs.SensorType == SensorType.Temperature)
                            {
                                System.Diagnostics.Debug.WriteLine(
                                    $"{Limbs.Name}: {Limbs.Value} °C");
                            } // This is for debugging purposes, to see all temperature sensors and their values.

                            if (Limbs.SensorType == SensorType.Temperature && Limbs.Name == "Core (Tctl/Tdie)")
                           {
                               temp = Limbs.Value;
                           }
                       }

                       return (Name: hardware.Name, Temp: temp );
                   }
               }

               return (Name: "CPU Unrecognized.", Temp: (float?)null);
           }
           finally
           {
               yopc.Close();
           }
       });

        CPU_Name.Text = $"Processor: {CPUtitle.Name}";

        CPU_Temp.Text = CPUtitle.Temp.HasValue ? $"Temperature: {CPUtitle.Temp.Value:F1} °C" : "Temperature: Idk. Do you know?";

    }
    
}
