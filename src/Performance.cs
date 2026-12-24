using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Globalization;
class Performance{
    [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread]static void Main(){
        Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
        SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new StarWindow(true));
    }
}
