// Type: CoolerDisplay2.Program
// Assembly: JL_Digital, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null

using System;
using System.Threading;
using System.Windows.Forms;

namespace CoolerDisplay2;

internal static class Program
{
  private static Mutex mutex;

  [STAThread]
  private static void Main(string[] args)
  {
    bool isSilent = args != null && Array.Exists(args, a => string.Equals(a, "--autostart", StringComparison.OrdinalIgnoreCase));
    bool createdNew;
    Program.mutex = new Mutex(true, Application.ProductName, out createdNew);
    if (createdNew)
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      Application.Run((Form) new Form1());
      try
      {
        Program.mutex.ReleaseMutex();
      }
      catch
      {
      }
      GC.KeepAlive(Program.mutex);
    }
    else
    {
      if (!isSilent)
      {
        int num = (int) MessageBox.Show("程序己经运行,不要重复打开！，Program already running,Don't repeat open !", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
      }
      Application.Exit();
    }
  }
}
