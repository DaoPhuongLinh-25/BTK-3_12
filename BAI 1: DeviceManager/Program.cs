
using System;
using System.Windows.Forms;
using DeviceManager.Forms;

namespace DeviceManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new frmDeviceManager());
        }
    }
}
