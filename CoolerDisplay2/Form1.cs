// Type: CoolerDisplay2.Form1
// Assembly: JL_Digital, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null


using LibreHardwareMonitor.Hardware;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Management;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace CoolerDisplay2;

public class Form1 : Form
{
  private const int ProductVer = 0;
  private const int ProductVer_User = 0;
  private const int ProductVer_Producter = 1;
  private const int Customer_None = 0;
  private const int Customer_Cooleo = 1;
  private const int Customer_2 = 2;
  private int Customer = 2;
  private int Test_Status;
  private const uint Debug = 1;
  private string[] System_Data = new string[100];
  private string[] ArryPort;
  private int Port_cnt;
  private int ScanPort_Point;
  private string[] PortName = new string[100];
  private int PortName_cnt;
  private byte[] rx_data = new byte[20];
  private byte[] tx_data = new byte[20];
  private byte[] Signal = new byte[20];
  private long time_cnt;
  private byte[] time_byte = new byte[8];
  private byte dis_select;
  private float CPU_Info_Temp;
  private float CPU_Info_Load;
  private float CPU_Fan_RPM;
  private float CPU_Info_CLK;
  private float CPU_Info_Power;
  private float[] CPU_Temp = new float[2];
  private float[] CPU_Load = new float[2];
  private float[] CPU_FanRPM = new float[2];
  private int cpu_temp_get_flag;
  private int cpu_load_get_flag;
  private int cpu_fan_get_flag;
  private int cpu_clk_get_flag;
  private int cpu_power_get_flag;
  private int data_send_flag;
  private bool _isScanning;
  private int _consecutiveWriteFailures;
  private DateTime _lastScanUtc = DateTime.MinValue;
  private readonly List<byte> _rxBuffer = new List<byte>(32);
  private bool _isLoadingConfig;
  private Computer myComputer = new Computer();
  private Form1.UpdateVisitor updateVisitor = new Form1.UpdateVisitor();
  private const string QuickName = "JL Digital";
  private const int form1_width = 550;
  private const int form1_height = 600;
  private Bitmap myImage;
  private int PBwidth;
  private int PBheight;
  private Point p1;
  private Point p2;
  private Graphics g;
  private int[] wave_temp = new int[100];
  private int[] wave_usage = new int[100];
  private int wave_point;
  private int wave_comp;
  private const float sampleFrequencyMillis = 1000f;
  protected object syncLock = new object();
  protected PerformanceCounter counter;
  protected float lastSample;
  protected DateTime lastSampleTime;
  private Bitmap map;
  private IContainer components;
  private SerialPort serialPort1;
  private SerialPort serialPort2;
  private SerialPort serialPort3;
  private SerialPort serialPort4;
  private SerialPort serialPort5;
  private Timer timer1;
  private Timer timer2;
  private Timer timer3;
  private Timer timer4;
  private Timer timer5;
  private Timer timer6;
  private ContextMenuStrip contextMenuStrip1;
  private ToolStripMenuItem toolStripMenuItem1;
  private ToolStripMenuItem toolStripMenuItem2;
  private ToolStripMenuItem toolStripMenuItem3;
  private NotifyIcon notifyIcon1;
  private ComboBox comboBox2;
  private ComboBox comboBox3;
  private ComboBox comboBox4;
  private Label label1;
  private Label label2;
  private Label label3;
  private Label label4;
  private Label label5;
  private RichTextBox richTextBox1;
  private Label label6;
  private Label label7;
  private CheckBox checkBox1;
  private ToolStripMenuItem toolStripMenuItem4;
  private ToolStripMenuItem toolStripMenuItem5;
  private ToolStripMenuItem toolStripMenuItem6;
  private ToolStripMenuItem toolStripMenuItem7;
  private Label label10;
  private ToolStripMenuItem toolStripMenuItem8;
  private ToolStripMenuItem toolStripMenuItem9;
  private ToolStripMenuItem toolStripMenuItem10;
  private GroupBox groupBox1;
  private Label label11;
  private Label label12;
  private Label label14;
  private Label label15;
  private Label label16;
  private Timer timer7;
  private Label label13;
  private Label label8;
  private Label label9;
  private Label label17;
  private Label label18;
  private ToolStripMenuItem toolStripMenuItem11;
  private ToolStripMenuItem toolStripMenuItem12;
  private PictureBox pictureBox3;
  private Timer timer8;
  private Button button1;
  private Button button2;

  private string SystemStartPath => Environment.GetFolderPath(Environment.SpecialFolder.Startup);

  private string appAllPath => Process.GetCurrentProcess().MainModule.FileName;

  private string desktopPath
  {
    get => Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
  }

  public Form1() => this.InitializeComponent();

  private void button2_Click(object sender, EventArgs e) => this.Hide();

  private void LoadConfig()
  {
    string path = AppDomain.CurrentDomain.BaseDirectory + "Config_Data.Dat";
    string[] strArray = new string[100];
    try
    {
      StreamReader streamReader = new StreamReader(path);
      try
      {
        for (uint index = 0; index < 100U; ++index)
          this.System_Data[(int) index] = streamReader.ReadLine();
      }
      catch
      {
        int num = (int) MessageBox.Show("没读到参数");
      }
    }
    catch
    {
      this.System_Data[0] = "Chinese";
      this.System_Data[1] = "2";
      this.System_Data[2] = "1";
      this.System_Data[3] = "4";
      this.System_Data[4] = "Checked";
      File.WriteAllLines(path, this.System_Data);
    }
  }

  private void SaveConfig()
  {
    string path = AppDomain.CurrentDomain.BaseDirectory + "Config_Data.Dat";
    this.System_Data[1] = this.comboBox4.SelectedIndex.ToString();
    this.System_Data[2] = this.comboBox3.SelectedIndex.ToString();
    this.System_Data[3] = this.comboBox2.SelectedIndex.ToString();
    this.System_Data[4] = this.checkBox1.CheckState.ToString();
    string[] systemData = this.System_Data;
    File.WriteAllLines(path, systemData);
  }

  private void Data_to_ctr()
  {
    if (this.System_Data[0] == "Chinese")
    {
      this.ChangeLangurage(0U);
      this.checkBox1.Text = "开机启动";
    }
    else
      this.ChangeLangurage(1U);
    try
    {
      this.comboBox4.SelectedIndex = Convert.ToInt32(this.System_Data[1]);
    }
    catch
    {
      this.comboBox4.SelectedIndex = 0;
    }
    try
    {
      this.comboBox3.SelectedIndex = Convert.ToInt32(this.System_Data[2]);
    }
    catch
    {
      this.comboBox3.SelectedIndex = 0;
    }
    try
    {
      this.comboBox2.SelectedIndex = Convert.ToInt32(this.System_Data[3]);
    }
    catch
    {
      this.comboBox2.SelectedIndex = 0;
    }
    try
    {
      if (this.System_Data[4] == "Checked")
        this.checkBox1.Checked = true;
      else
        this.checkBox1.Checked = false;
    }
    catch
    {
      this.checkBox1.Checked = true;
    }
  }

  private void ChangeLangurage(uint flag)
  {
    if (flag == 0U)
    {
      this.toolStripMenuItem1.Text = "显示窗口";
      this.toolStripMenuItem2.Text = "隐藏窗口";
      this.toolStripMenuItem3.Text = "退出";
      this.toolStripMenuItem4.Text = "显示内容";
      this.toolStripMenuItem5.Text = "温度";
      this.toolStripMenuItem6.Text = "使用率";
      this.toolStripMenuItem7.Text = "温度+使用率";
      this.toolStripMenuItem8.Text = "语言Language";
      this.toolStripMenuItem9.Text = "简体中文";
      this.toolStripMenuItem10.Text = "English";
      this.toolStripMenuItem11.Text = "关于";
      this.toolStripMenuItem12.Text = "重连设备";
      this.comboBox2.Items.Clear();
      this.comboBox2.Items.Add((object) "熄屏");
      this.comboBox2.Items.Add((object) "1");
      this.comboBox2.Items.Add((object) "2");
      this.comboBox2.Items.Add((object) "3");
      this.comboBox2.Items.Add((object) "4");
      this.comboBox2.Items.Add((object) "5");
      this.comboBox3.Items.Clear();
      this.comboBox3.Items.Add((object) "5");
      this.comboBox3.Items.Add((object) "10");
      this.comboBox3.Items.Add((object) "15");
      this.comboBox3.Items.Add((object) "20");
      this.comboBox3.Items.Add((object) "25");
      this.comboBox3.Items.Add((object) "30");
      this.comboBox3.Items.Add((object) "40");
      this.comboBox3.Items.Add((object) "50");
      this.comboBox3.Items.Add((object) "60");
      this.comboBox4.Items.Clear();
      this.comboBox4.Items.Add((object) "CPU温度");
      this.comboBox4.Items.Add((object) "CPU使用率");
      this.comboBox4.Items.Add((object) "CPU温度+使用率");
      this.comboBox4.Text = "System_Data[1]";
      this.label1.Text = "亮度";
      this.label2.Text = "切换时间";
      this.label3.Text = "CPU温度";
      this.label4.Text = "CPU使用率";
      this.label5.Text = "显示内容";
      this.label8.Text = "CPU功率";
      this.label16.Text = "CPU时钟";
      this.label17.Text = "连接设备:";
      this.checkBox1.Text = "Luanch at windows startup";
      this.groupBox1.Text = "设置";
    }
    else
    {
      this.toolStripMenuItem1.Text = "Show Form";
      this.toolStripMenuItem2.Text = "Hide Form";
      this.toolStripMenuItem3.Text = "Exit";
      this.toolStripMenuItem4.Text = "Display Slect";
      this.toolStripMenuItem5.Text = "Temp";
      this.toolStripMenuItem6.Text = "Usage";
      this.toolStripMenuItem7.Text = "Temp & Usage";
      this.toolStripMenuItem8.Text = "Language语言";
      this.toolStripMenuItem9.Text = "简体中文";
      this.toolStripMenuItem10.Text = "English";
      this.toolStripMenuItem11.Text = "About";
      this.toolStripMenuItem12.Text = "ConnectDevice";
      this.comboBox2.Items.Clear();
      this.comboBox2.Items.Add((object) "Off");
      this.comboBox2.Items.Add((object) "1");
      this.comboBox2.Items.Add((object) "2");
      this.comboBox2.Items.Add((object) "3");
      this.comboBox2.Items.Add((object) "4");
      this.comboBox2.Items.Add((object) "5");
      this.comboBox3.Items.Clear();
      this.comboBox3.Items.Add((object) "5");
      this.comboBox3.Items.Add((object) "10");
      this.comboBox3.Items.Add((object) "15");
      this.comboBox3.Items.Add((object) "20");
      this.comboBox3.Items.Add((object) "25");
      this.comboBox3.Items.Add((object) "30");
      this.comboBox3.Items.Add((object) "40");
      this.comboBox3.Items.Add((object) "50");
      this.comboBox3.Items.Add((object) "60");
      this.comboBox4.Items.Clear();
      this.comboBox4.Items.Add((object) "CPU Temp");
      this.comboBox4.Items.Add((object) "CPU Usage");
      this.comboBox4.Items.Add((object) "CPU Temp and Usage");
      this.comboBox4.Text = "System_Data[1]";
      this.label1.Text = "Brightness";
      this.label2.Text = "Select time";
      this.label3.Text = "CPU Temp";
      this.label4.Text = "CPU Usage";
      this.label5.Text = "DisplaySelect";
      this.label8.Text = "CPU Power";
      this.label16.Text = "CPU Clock";
      this.label17.Text = "Connect Device:";
      this.checkBox1.Text = "Luanch at windows startup";
      this.groupBox1.Text = "Seting";
    }
  }

  private void Check_process_do()
  {
    Process currentProcess = Process.GetCurrentProcess();
    Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
    if (processesByName.Length <= 1)
      return;
    if (MessageBox.Show("检测到进程已启动，是否关闭之前的进程？Process already running,close process!", "提示Warn", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
    {
      foreach (Process process in processesByName)
      {
        if (process.Id != currentProcess.Id)
          process.Kill();
      }
    }
    else
      currentProcess.Kill();
  }

  private void Form1_Load(object sender, EventArgs e)
  {
    if (this.Customer == 0)
      this.Text = "CPU_Info";
    else if (this.Customer == 2)
      this.Text = "JL Digita 1.0";
    else if (this.Customer == 1)
      this.Text = "COOLLEO-Digita 2.0";
    this.label6.Text = "0";
    this.label7.Text = "0";
    this.label9.Text = "0W";
    this.label9.Text = "0W";
    this.label15.Text = "0";
    this.Width = 550;
    this.Height = 600;
    this._isLoadingConfig = true;
    try
    {
      this.LoadConfig();
      this.Data_to_ctr();
    }
    finally
    {
      this._isLoadingConfig = false;
    }
    SystemEvents.PowerModeChanged += new PowerModeChangedEventHandler(this.OnPowerModeChanged);
    this.time_cnt = DateTime.Now.Ticks;
    this.Signal[0] = (byte) 49;
    this.Signal[1] = (byte) 56;
    this.Signal[2] = (byte) 49;
    this.Signal[3] = (byte) 52;
    this.Signal[4] = (byte) 50;
    this.Signal[5] = (byte) 54;
    this.Signal[6] = (byte) 49;
    this.Signal[7] = (byte) 49;
    this.Signal[8] = (byte) 57;
    this.Signal[9] = (byte) 56;
    this.Signal[10] = (byte) 56;
    this.Signal[11] = (byte) 49;
    this.Signal[12] = (byte) 49;
    this.Signal[13] = (byte) 49;
    this.myComputer.Open();
    this.myComputer.IsCpuEnabled = true;
  }

  private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
  {
    this.Visible = true;
    this.WindowState = FormWindowState.Normal;
  }

  private void button3_Click(object sender, EventArgs e)
  {
    if (this.System_Data[0] == "Chinese")
    {
      this.ChangeLangurage(1U);
      this.System_Data[0] = "English";
    }
    else
    {
      this.ChangeLangurage(0U);
      this.System_Data[0] = "Chinese";
    }
    this.Data_to_ctr();
  }

  private void button4_Click(object sender, EventArgs e) => this.timer3.Enabled = true;

  private void Connect_Dev()
  {
    this._isScanning = true;
    this._lastScanUtc = DateTime.UtcNow;
    this._consecutiveWriteFailures = 0;
    lock (this._rxBuffer)
      this._rxBuffer.Clear();
    this.timer1.Enabled = false;
    this.timer3.Enabled = false;
    this.PortName_cnt = 0;
    this.label18.BackColor = System.Drawing.Color.Silver;
    try
    {
      if (this.serialPort1.IsOpen)
        this.serialPort1.Close();
    }
    catch
    {
    }
    try
    {
      if (this.serialPort2.IsOpen)
        this.serialPort2.Close();
    }
    catch
    {
    }
    try
    {
      if (this.serialPort3.IsOpen)
        this.serialPort3.Close();
    }
    catch
    {
    }
    try
    {
      if (this.serialPort4.IsOpen)
        this.serialPort4.Close();
    }
    catch
    {
    }
    this.richTextBox1.Text = "";
    this.ArryPort = Form1.GetSerialPort();
    this.Port_cnt = this.ArryPort.Length;
    this.richTextBox1.Text += "ScanPort\n";
    for (int index = 0; index < this.Port_cnt; ++index)
    {
      RichTextBox richTextBox1 = this.richTextBox1;
      richTextBox1.Text = $"{richTextBox1.Text}{this.ArryPort[index]}\n";
    }
    this.ScanPort_Point = 0;
    this.timer1.Interval = 1;
    this.richTextBox1.Text += "Start Scan Device\n";
    this.timer1.Enabled = true;
  }

  private void Conecct_dev(string port_name) => this.serialPort1.PortName = port_name;

  private void timer1_Tick(object sender, EventArgs e)
  {
    this.timer1.Interval = 1000;
    if (this.ScanPort_Point < this.Port_cnt)
    {
      try
      {
        try
        {
          if (this.serialPort1.IsOpen)
            this.serialPort1.Close();
        }
        catch
        {
        }
        lock (this._rxBuffer)
          this._rxBuffer.Clear();
        int startIndex = this.ArryPort[this.ScanPort_Point].IndexOf("(") + 1;
        int num = this.ArryPort[this.ScanPort_Point].IndexOf(")");
        this.serialPort1.PortName = this.ArryPort[this.ScanPort_Point].Substring(startIndex, num - startIndex);
        RichTextBox richTextBox1 = this.richTextBox1;
        richTextBox1.Text = $"{richTextBox1.Text}Connect:{this.serialPort1.PortName}\n";
        this.serialPort1.Open();
        this.time_cnt = DateTime.Now.Ticks;
        this.time_byte[0] = (byte) ((ulong) this.time_cnt & (ulong) byte.MaxValue);
        this.time_byte[1] = (byte) ((ulong) (this.time_cnt >> 8) & (ulong) byte.MaxValue);
        this.time_byte[2] = (byte) ((ulong) (this.time_cnt >> 16 /*0x10*/) & (ulong) byte.MaxValue);
        this.time_byte[3] = (byte) ((ulong) (this.time_cnt >> 24) & (ulong) byte.MaxValue);
        for (int index = 0; index < 4; ++index)
          this.tx_data[index] = this.time_byte[index];
        this.serialPort1.Write(this.tx_data, 0, 4);
      }
      catch
      {
        ++this.ScanPort_Point;
        RichTextBox richTextBox1 = this.richTextBox1;
        richTextBox1.Text = $"{richTextBox1.Text}Connect:{this.serialPort1.PortName} Fail\n";
        return;
      }
      ++this.ScanPort_Point;
    }
    else
    {
      this.timer1.Enabled = false;
      this._isScanning = false;
      this.timer3.Enabled = this.PortName_cnt > 0;
      try
      {
        if (this.serialPort1.IsOpen)
          this.serialPort1.Close();
      }
      catch
      {
      }
    }
  }
    // --- INI LANDMARK DIA ---
    private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            int count = this.serialPort1.BytesToRead;
            if (count <= 0)
                return;

            byte[] chunk = new byte[count];
            int bytesRead = this.serialPort1.Read(chunk, 0, count);
            if (bytesRead <= 0)
                return;

            byte[] buffer = null;
            lock (this._rxBuffer)
            {
                for (int i = 0; i < bytesRead; ++i)
                    this._rxBuffer.Add(chunk[i]);

                if (this._rxBuffer.Count > 64)
                    this._rxBuffer.Clear();

                if (this._rxBuffer.Count >= 16)
                {
                    buffer = new byte[16];
                    for (int i = 0; i < 16; ++i)
                        buffer[i] = this._rxBuffer[i];
                    this._rxBuffer.RemoveRange(0, 16);
                }
            }

            if (buffer == null)
                return;

            string hexLine = "";
            for (int index = 0; index < 16; ++index)
            {
                string str = Convert.ToString(buffer[index], 16).ToUpper();
                if (str.Length == 1)
                    str = "0" + str;
                hexLine += str;
            }

            if (this.IsHandleCreated && !this.IsDisposed)
                this.BeginInvoke(new Action(() => this.richTextBox1.Text += hexLine + "\n"));

            for (int index = 0; index < 4; ++index)
            {
                this.rx_data[index] = (byte)((uint)buffer[index] ^ (uint)buffer[12 + index]);
                this.rx_data[4 + index] = (byte)((uint)buffer[4 + index] ^ (uint)buffer[12 + index]);
                this.rx_data[8 + index] = (byte)((uint)buffer[8 + index] ^ (uint)buffer[12 + index]);
                this.rx_data[12 + index] = buffer[12 + index];
            }
            for (int index = 0; index < 11; ++index)
            {
                if ((int)this.rx_data[index] != (int)this.Signal[index])
                    return;
            }
            for (int index = 0; index < 4; ++index)
            {
                if ((int)this.rx_data[12 + index] != (int)this.time_byte[index])
                    return;
            }

            string matchedPort = this.serialPort1.PortName;
            bool alreadyAdded = false;
            for (int i = 0; i < this.PortName_cnt; ++i)
            {
                if (this.PortName[i] == matchedPort)
                {
                    alreadyAdded = true;
                    break;
                }
            }
            if (!alreadyAdded)
            {
                this.PortName[this.PortName_cnt] = matchedPort;
                ++this.PortName_cnt;
            }
            this._consecutiveWriteFailures = 0;

            if (this.IsHandleCreated && !this.IsDisposed)
            {
                this.BeginInvoke(new Action(() =>
                {
                    RichTextBox richTextBox1 = this.richTextBox1;
                    richTextBox1.Text = $"{richTextBox1.Text}Connected:{matchedPort}\n";
                    this.label18.BackColor = System.Drawing.Color.GreenYellow;
                }));
            }
        }
        catch
        {
        }
    }


    private static string[] MulGetHardwareInfo(Form1.HardwareEnum hardType, string propKey)
  {
    List<string> stringList = new List<string>();
    try
    {
      using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select * from " + hardType.ToString()))
      {
        foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
        {
          if (managementBaseObject.Properties[propKey].Value != null && managementBaseObject.Properties[propKey].Value.ToString().Contains("COM") && managementBaseObject.Properties[propKey].Value.ToString().Contains("USB"))
            stringList.Add(managementBaseObject.Properties[propKey].Value.ToString());
        }
        managementObjectSearcher.Dispose();
      }
      return stringList.ToArray();
    }
    catch
    {
      return stringList.ToArray();
    }
  }

  public static string[] GetSerialPort()
  {
    return Form1.MulGetHardwareInfo(Form1.HardwareEnum.Win32_PnPEntity, "Name");
  }

    private void timer2_Tick(object sender, EventArgs e)
    {
        ushort num1 = 0;
        this.cpu_fan_get_flag = 0;
        this.cpu_load_get_flag = 0;
        this.cpu_temp_get_flag = 0;
        this.cpu_clk_get_flag = 0;
        try
        {
            this.myComputer.Accept((IVisitor)this.updateVisitor);
        }
        catch
        {
        }
        for (int index1 = 0; index1 < this.myComputer.Hardware.Count; ++index1)
        {
            if (this.myComputer.Hardware[index1].HardwareType == HardwareType.Cpu)
            {
                try
                {
                    bool tempFound = false;
                    bool powerFound = false;

                    foreach (var sensor in this.myComputer.Hardware[index1].Sensors)
                    {
                        if (!sensor.Value.HasValue) continue;

                        // 1. BACA TEMPERATURE CPU
                        if (sensor.SensorType == SensorType.Temperature)
                        {
                            if (sensor.Name.Contains("Package") || sensor.Name.Contains("Tctl") ||
                                sensor.Name.Contains("Tdie") || sensor.Name.Contains("Core Max") || !tempFound)
                            {
                                this.CPU_Info_Temp = (float)sensor.Value.Value;
                                this.label6.Text = ((int)this.CPU_Info_Temp).ToString() + "℃";
                                tempFound = true;
                                this.cpu_temp_get_flag = 1;
                            }
                        }

                        // 2. BACA WATT CPU (POWER)
                        else if (sensor.SensorType == SensorType.Power)
                        {
                            if (sensor.Name.Contains("Package") || sensor.Name.Contains("CPU Package") || !powerFound)
                            {
                                this.CPU_Info_Power = (float)sensor.Value.Value;
                                this.label9.Text = ((int)this.CPU_Info_Power).ToString() + "W";
                                powerFound = true;
                                this.cpu_power_get_flag = 1;
                            }
                        }

                        // 3. BACA PENGGUNAAN (LOAD)
                        else if (sensor.SensorType == SensorType.Load && sensor.Name.Contains("Total"))
                        {
                            this.CPU_Info_Load = (float)sensor.Value.Value;
                            this.label7.Text = ((int)this.CPU_Info_Load).ToString() + "%";
                            this.cpu_load_get_flag = 1;
                        }

                        // 4. BACA KELAJUAN JAM (CLOCK)
                        else if (sensor.SensorType == SensorType.Clock && (sensor.Name.Contains("Core #1") || sensor.Name.Contains("CPU Core #1")))
                        {
                            this.CPU_Info_CLK = (float)sensor.Value.Value;
                            double clkGHz = Math.Round(this.CPU_Info_CLK / 1000.0, 1);
                            this.label15.Text = clkGHz.ToString("0.0") + "GHz";
                            this.cpu_clk_get_flag = 1;
                        }

                        // 5. BACA KIPAS
                        else if (sensor.SensorType == SensorType.Fan && sensor.Name.Contains("Fan #2"))
                        {
                            this.CPU_Fan_RPM = (float)sensor.Value.Value;
                            this.cpu_fan_get_flag = 1;
                        }
                    }
                }
                catch
                {
                }
            }

            // KEKALKAN LOGIK MOTHERBOARD ASAL
            if (this.myComputer.Hardware[index1].HardwareType == HardwareType.Motherboard)
            {
                try
                {
                    if (this.cpu_fan_get_flag == 0)
                    {
                        for (int index7 = 0; index7 < this.myComputer.Hardware[index1].SubHardware.Length; ++index7)
                        {
                            try
                            {
                                if (this.cpu_fan_get_flag == 0)
                                {
                                    for (int index8 = 0; index8 < this.myComputer.Hardware[index1].SubHardware[index7].Sensors.Length; ++index8)
                                    {
                                        if (this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index8].Name == "Fan #2" && this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index8].SensorType == SensorType.Fan)
                                        {
                                            this.CPU_Fan_RPM = (float)(int)this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index8].Value.Value;
                                            this.label9.Text = this.CPU_Fan_RPM.ToString() + "rpm";
                                            this.cpu_fan_get_flag = 1;
                                            break;
                                        }
                                    }
                                }
                            }
                            catch
                            {
                            }
                            try
                            {
                                if (this.cpu_temp_get_flag == 0)
                                {
                                    for (int index9 = 0; index9 < this.myComputer.Hardware[index1].SubHardware[index7].Sensors.Length; ++index9)
                                    {
                                        if (this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index9].Name == "Temperature #1" && this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index9].SensorType == SensorType.Temperature)
                                        {
                                            this.CPU_Info_Temp = (float)(int)this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index9].Value.Value;
                                            this.label6.Text = this.CPU_Info_Temp.ToString() + "℃";
                                            this.cpu_temp_get_flag = 1;
                                            break;
                                        }
                                        if (this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index9].Name == "Temperature #2" && this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index9].SensorType == SensorType.Temperature)
                                        {
                                            this.CPU_Info_Temp = (float)(int)this.myComputer.Hardware[index1].SubHardware[index7].Sensors[index9].Value.Value;
                                            this.label6.Text = this.CPU_Info_Temp.ToString() + "℃";
                                            this.cpu_temp_get_flag = 1;
                                            break;
                                        }
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }
                    }
                }
                catch
                {
                }
            }
        }
        if (this.wave_point >= 92)
        {
            this.wave_point = 92;
            if (this.wave_comp == 0)
            {
                this.wave_comp = 1;
                for (int index = 0; index < 91; ++index)
                {
                    this.wave_temp[index] = this.wave_temp[index + 1];
                    this.wave_usage[index] = this.wave_usage[index + 1];
                }
                this.wave_temp[91] = this.wave_temp[91];
            }
            else
            {
                for (int index = 0; index < 92; ++index)
                {
                    this.wave_temp[index] = this.wave_temp[index + 1];
                    this.wave_usage[index] = this.wave_usage[index + 1];
                }
            }
        }
        int num4 = Convert.ToInt32(this.CPU_Info_Temp);
        if (num4 > 100)
            num4 = 100;
        this.wave_temp[this.wave_point] = num4;
        int num5 = Convert.ToInt32(this.CPU_Info_Load);
        if (num5 > 100)
            num5 = 100;
        this.wave_usage[this.wave_point] = num5;
        ++this.wave_point;
        this.DrawWave();
    }

    private void timer3_Tick(object sender, EventArgs e)
  {
    int count = 0;
    if (this.PortName_cnt >= 1)
    {
      if ((double) this.CPU_Info_Temp < 0.0)
        this.CPU_Info_Temp = 0.0f;
      this.CPU_Info_Load %= 256f;
      this.CPU_Info_Temp %= 256f;
      this.tx_data[0] = Convert.ToByte(this.CPU_Info_Temp);
      this.tx_data[1] = Convert.ToByte(this.CPU_Info_Load);
      if (this.comboBox2.SelectedIndex == 0)
        this.tx_data[2] = (byte) 0;
      else if (this.comboBox2.SelectedIndex == 1)
        this.tx_data[2] = (byte) 1;
      else if (this.comboBox2.SelectedIndex == 2)
        this.tx_data[2] = (byte) 2;
      else if (this.comboBox2.SelectedIndex == 3)
        this.tx_data[2] = (byte) 3;
      else if (this.comboBox2.SelectedIndex == 4)
        this.tx_data[2] = (byte) 4;
      if (this.comboBox4.SelectedIndex == 0)
        this.tx_data[2] |= (byte) 64 /*0x40*/;
      else if (this.comboBox4.SelectedIndex == 1)
        this.tx_data[2] |= (byte) 128 /*0x80*/;
      else if (this.comboBox4.SelectedIndex == 2)
        this.tx_data[2] |= this.dis_select;
      if ((double) this.CPU_Fan_RPM > 9999.0)
        this.CPU_Fan_RPM = 9999f;
      if ((double) this.CPU_Info_CLK > 9999.0)
        this.CPU_Info_CLK = 9999f;
      if ((double) this.CPU_Info_CLK > (double) ushort.MaxValue || (double) this.CPU_Info_CLK < 0.0)
        this.CPU_Info_CLK = 0.0f;
      this.tx_data[3] = Convert.ToByte((int) Convert.ToInt16(this.CPU_Fan_RPM) & (int) byte.MaxValue);
      this.tx_data[4] = Convert.ToByte((int) Convert.ToInt16(this.CPU_Fan_RPM) >> 8 & (int) byte.MaxValue);
      this.tx_data[5] = Convert.ToByte((int) Convert.ToInt16(this.CPU_Info_CLK) & (int) byte.MaxValue);
      this.tx_data[6] = Convert.ToByte((int) Convert.ToInt16(this.CPU_Info_CLK) >> 8 & (int) byte.MaxValue);
      this.tx_data[7] = Convert.ToByte((int) Convert.ToInt16(this.CPU_Info_Power) & (int) byte.MaxValue);
      this.tx_data[8] = Convert.ToByte((int) Convert.ToInt16(this.CPU_Info_Power) >> 8 & (int) byte.MaxValue);
      this.tx_data[9] = (byte) 0;
      this.tx_data[10] = (byte) 0;
      this.tx_data[11] = (byte) 0;
      this.tx_data[12] = (byte) 0;
      if (this.data_send_flag == 0)
      {
        count = 7;
        this.data_send_flag = 1;
      }
      else
      {
        count = 13;
        this.data_send_flag = 0;
      }
      try
      {
        if (this.serialPort1.PortName != this.PortName[0])
        {
          this.serialPort1.Close();
          this.serialPort1.PortName = this.PortName[0];
        }
        if (!this.serialPort1.IsOpen)
        {
          this.serialPort1.PortName = this.PortName[0];
          this.serialPort1.Open();
        }
        this.serialPort1.Write(this.tx_data, 0, count);
        this._consecutiveWriteFailures = 0;
      }
      catch
      {
        ++this._consecutiveWriteFailures;
        try
        {
          if (this.serialPort1.IsOpen)
            this.serialPort1.Close();
        }
        catch
        {
        }
      }
    }
    if (this.PortName_cnt >= 2)
    {
      try
      {
        if (this.serialPort2.PortName != this.PortName[1])
        {
          this.serialPort2.Close();
          this.serialPort2.PortName = this.PortName[1];
        }
        if (!this.serialPort2.IsOpen)
          this.serialPort2.Open();
        this.serialPort2.Write(this.tx_data, 0, count);
      }
      catch
      {
      }
    }
    if (this.PortName_cnt >= 3)
    {
      try
      {
        if (this.serialPort3.PortName != this.PortName[2])
        {
          this.serialPort3.Close();
          this.serialPort3.PortName = this.PortName[2];
        }
        if (!this.serialPort3.IsOpen)
          this.serialPort3.Open();
        this.serialPort3.Write(this.tx_data, 0, count);
      }
      catch
      {
      }
    }
    if (this.PortName_cnt < 4)
      return;
    try
    {
      if (this.serialPort4.PortName != this.PortName[3])
      {
        this.serialPort4.Close();
        this.serialPort4.PortName = this.PortName[3];
      }
      if (!this.serialPort4.IsOpen)
        this.serialPort4.Open();
      this.serialPort4.Write(this.tx_data, 0, count);
    }
    catch
    {
    }
  }

  private void timer4_Tick(object sender, EventArgs e)
  {
    if (this.dis_select == (byte) 64 /*0x40*/)
      this.dis_select = (byte) 128 /*0x80*/;
    else
      this.dis_select = (byte) 64 /*0x40*/;
  }

  private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
  {
    this.timer4.Enabled = this.comboBox4.SelectedIndex == 2;
    this.System_Data[1] = this.comboBox4.SelectedIndex.ToString();
  }

  private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
  {
    this.timer4.Interval = (int) Convert.ToSByte(this.comboBox3.Text) * 1000;
  }

  public void ProcessorUsage()
  {
    this.counter = new PerformanceCounter("Processor", "% Processor Time", "_Total", true);
  }

  public float GetCurrentValue()
  {
    if ((DateTime.UtcNow - this.lastSampleTime).TotalMilliseconds > 1000.0)
    {
      lock (this.syncLock)
      {
        if ((DateTime.UtcNow - this.lastSampleTime).TotalMilliseconds > 1000.0)
        {
          this.lastSample = this.counter.NextValue();
          this.lastSampleTime = DateTime.UtcNow;
        }
      }
    }
    this.label6.Text = ((int) Convert.ToUInt16((double) this.lastSample + 0.5)).ToString();
    return this.lastSample;
  }

  private void toolStripMenuItem1_Click(object sender, EventArgs e)
  {
    this.WindowState = FormWindowState.Normal;
    this.Width = 550;
    this.Height = 600;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Show();
  }

  private void toolStripMenuItem3_Click(object sender, EventArgs e)
  {
    try
    {
      this.SaveConfig();
    }
    catch
    {
    }
    try
    {
      this.myComputer.Close();
    }
    catch
    {
    }
    this.Dispose();
  }

  private void timer5_Tick(object sender, EventArgs e)
  {
    this.timer5.Enabled = false;
    this.Connect_Dev();
  }

  private void timer6_Tick(object sender, EventArgs e)
  {
    if (!this._isScanning)
    {
      int currentPortCount = Form1.GetSerialPort().Length;
      bool needsReconnect = currentPortCount != this.Port_cnt
        || this._consecutiveWriteFailures >= 4
        || (this.PortName_cnt == 0 && (DateTime.UtcNow - this._lastScanUtc).TotalSeconds >= 5.0);

      if (needsReconnect && currentPortCount > 0)
      {
        this.richTextBox1.Text += "Auto Reconnect Scan\n";
        this.Connect_Dev();
      }
    }
    if (this.System_Data[0] == "Chinese")
      this.label10.Text = "连接设备数量:" + this.Port_cnt.ToString();
    else
      this.label10.Text = "DeviceConnect:" + this.Port_cnt.ToString();
  }

  private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
  {
    if (e.Mode != PowerModes.Resume || !this.IsHandleCreated || this.IsDisposed)
      return;
    try
    {
      this.BeginInvoke(new Action(() =>
      {
        this.timer1.Enabled = false;
        this.timer3.Enabled = false;
        this._isScanning = false;
        this._consecutiveWriteFailures = 0;
        this.PortName_cnt = 0;
        try { if (this.serialPort1.IsOpen) this.serialPort1.Close(); } catch { }
        try { if (this.serialPort2.IsOpen) this.serialPort2.Close(); } catch { }
        try { if (this.serialPort3.IsOpen) this.serialPort3.Close(); } catch { }
        try { if (this.serialPort4.IsOpen) this.serialPort4.Close(); } catch { }
        this.timer5.Interval = 3000;
        this.timer5.Enabled = true;
      }));
    }
    catch
    {
    }
  }

  private void textBox8_TextChanged(object sender, EventArgs e)
  {
  }

  private void button1_Click(object sender, EventArgs e)
  {
    try
    {
      this.SaveConfig();
    }
    catch
    {
    }
    try
    {
      this.myComputer.Close();
    }
    catch
    {
    }
    this.Dispose();
  }

  private void toolStripMenuItem2_Click(object sender, EventArgs e) => this.Hide();

  private void toolStripMenuItem5_Click(object sender, EventArgs e)
  {
    this.comboBox4.SelectedIndex = 0;
  }

  private void Form1_FormClosing(object sender, FormClosingEventArgs e)
  {
  }

  private void Form1_FormClosed(object sender, FormClosedEventArgs e)
  {
  }

        private List<string> GetQuickFromFolder(string directory, string targetPath)
  {
    List<string> quickFromFolder = new List<string>();
    quickFromFolder.Clear();
    string[] files = Directory.GetFiles(directory, "*.lnk");
    if (files == null || files.Length < 1)
      return quickFromFolder;
    for (int index = 0; index < files.Length; ++index)
    {
      if (this.GetAppPathFromQuick(files[index]) == targetPath)
        quickFromFolder.Add(files[index]);
    }
    return quickFromFolder;
  }

    private string GetAppPathFromQuick(string shortcutPath)
    {
        if (!File.Exists(shortcutPath))
            return "";

        try
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            return shortcut.TargetPath;
        }
        catch
        {
            return "";
        }
    }

    private bool CreateShortcut(
      string directory,
      string shortcutName,
      string targetPath,
      string description = null,
      string iconLocation = null)
    {
        try
        {
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string PathLink = Path.Combine(directory, $"{shortcutName}.lnk");
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic shortcut = shell.CreateShortcut(PathLink);

            shortcut.TargetPath = targetPath;
            shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
            shortcut.WindowStyle = 1;
            shortcut.Description = description;
            shortcut.IconLocation = string.IsNullOrWhiteSpace(iconLocation) ? targetPath : iconLocation;
            shortcut.Save();
            return true;
        }
        catch
        {
            return false;
        }
    }


    private void DeleteFile(string path)
  {
    if (File.GetAttributes(path) == FileAttributes.Directory)
      Directory.Delete(path, true);
    else
      File.Delete(path);
  }

  public void CreateDesktopQuick(string desktopPath = "", string quickName = "", string appPath = "")
  {
    if (this.GetQuickFromFolder(desktopPath, appPath).Count >= 1)
      return;
    this.CreateShortcut(desktopPath, quickName, appPath, "软件描述");
  }

  public void SetMeAutoStart(bool onOff = true)
  {
    if (onOff)
    {
      List<string> quickFromFolder = this.GetQuickFromFolder(this.SystemStartPath, this.appAllPath);
      if (quickFromFolder.Count >= 2)
      {
        for (int index = 1; index < quickFromFolder.Count; ++index)
          this.DeleteFile(quickFromFolder[index]);
      }
      else
      {
        if (quickFromFolder.Count >= 1)
          return;
        this.CreateShortcut(this.SystemStartPath, "JL Digital", this.appAllPath, "Coolleo_Digital");
      }
    }
    else
    {
      List<string> quickFromFolder = this.GetQuickFromFolder(this.SystemStartPath, this.appAllPath);
      if (quickFromFolder.Count <= 0)
        return;
      for (int index = 0; index < quickFromFolder.Count; ++index)
        this.DeleteFile(quickFromFolder[index]);
    }
  }

  private void checkBox1_CheckedChanged(object sender, EventArgs e)
  {
    if (this._isLoadingConfig)
      return;
    Form1.SetMeStart(this.checkBox1.Checked);
  }

  private void toolStripMenuItem6_Click(object sender, EventArgs e)
  {
    this.comboBox4.SelectedIndex = 1;
  }

  private void toolStripMenuItem7_Click(object sender, EventArgs e)
  {
    this.comboBox4.SelectedIndex = 2;
  }

  private void toolStripMenuItem9_Click(object sender, EventArgs e)
  {
    this.System_Data[0] = "Chinese";
    this.ChangeLangurage(0U);
    this.Data_to_ctr();
  }

  private void toolStripMenuItem10_Click(object sender, EventArgs e)
  {
    this.System_Data[0] = "English";
    this.ChangeLangurage(1U);
    this.Data_to_ctr();
  }

  private void button4_Click_1(object sender, EventArgs e) => this.Connect_Dev();

  private void button5_Click(object sender, EventArgs e)
  {
    this.Connect_Dev();
    string s = "";
    foreach (ManagementObject managementObject in new ManagementObjectSearcher("root\\WMI", "select * from MSAcpi_ThermalZoneTemperature").Get())
      s += managementObject.Properties["CurrentTemperature"].Value.ToString();
    double num = ((double) float.Parse(s) - 2732.0) / 10.0;
  }

  private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
  {
    e.Cancel = true;
    this.Hide();
  }

  private void Form1_FormClosed_1(object sender, FormClosedEventArgs e)
  {
    try
    {
      this.SaveConfig();
    }
    catch
    {
    }
    try
    {
      this.myComputer.Close();
    }
    catch
    {
    }
    this.Dispose();
  }

  private void Form1_Shown(object sender, EventArgs e)
  {
    this.Hide();
    this.Opacity = 1.0;
  }

  private void toolStripMenuItem11_Click(object sender, EventArgs e)
  {
    Process.Start("https://www.coolleo.com/downloads");
  }

  private void toolStripMenuItem12_Click(object sender, EventArgs e) => this.Connect_Dev();

  private void ClearWave()
  {
    this.pictureBox3.Focus();
    Graphics.FromImage((Image) new Bitmap(this.pictureBox3.Width, this.pictureBox3.Height));
    Graphics graphics = this.pictureBox3.CreateGraphics();
    for (int index = 0; index < 59; ++index)
    {
      int x1 = index * 9;
      int x2 = x1 + 9;
      graphics.DrawLine(new Pen(System.Drawing.Color.FromArgb(0, 0, 0)), x1, 259 - Convert.ToInt32((double) this.wave_temp[index] * 2.58), x2, 259 - Convert.ToInt32((double) this.wave_temp[index + 1] * 2.58));
      graphics.DrawLine(new Pen(System.Drawing.Color.FromArgb(0, 0, 0)), x1, 259 - Convert.ToInt32((double) this.wave_usage[index] * 2.58), x2, 259 - Convert.ToInt32((double) this.wave_usage[index + 1] * 2.58));
    }
    graphics.Dispose();
  }

  private void DrawWave()
  {
    int num1 = 10;
    int num2 = 10;
    if (this.map == null)
    {
      this.map = new Bitmap(this.pictureBox3.Width, this.pictureBox3.Height);
      this.pictureBox3.Image = (Image) this.map;
    }
    lock (this.map)
    {
      using (Graphics graphics = Graphics.FromImage((Image) this.map))
      {
        graphics.FillRectangle(Brushes.Black, 0, 0, this.pictureBox3.Width, this.pictureBox3.Height);
        for (int index = 0; index < num1; ++index)
          graphics.DrawLine(new Pen(System.Drawing.Color.FromArgb(50, 50, 50)), (index + 1) * this.pictureBox3.Width / num1, 0, (index + 1) * this.pictureBox3.Width / num1, this.pictureBox3.Height);
        for (int index = 0; index < num2; ++index)
          graphics.DrawLine(new Pen(System.Drawing.Color.FromArgb(50, 50, 50)), 0, (index + 1) * this.pictureBox3.Height / num2, this.pictureBox3.Width, (index + 1) * this.pictureBox3.Height / num2);
        if (this.wave_point > 2)
        {
          for (int index = 0; index < this.wave_point - 1; ++index)
          {
            int x1 = index * 6;
            int x2 = x1 + 6;
            graphics.DrawLine(new Pen(System.Drawing.Color.FromArgb((int) byte.MaxValue, 0, 0)), x1, 259 - Convert.ToInt32((double) this.wave_temp[index] * 2.58), x2, 259 - Convert.ToInt32((double) this.wave_temp[index + 1] * 2.58));
            graphics.DrawLine(new Pen(System.Drawing.Color.FromArgb(0, (int) byte.MaxValue, 0)), x1, 259 - Convert.ToInt32((double) this.wave_usage[index] * 2.58), x2, 259 - Convert.ToInt32((double) this.wave_usage[index + 1] * 2.58));
          }
        }
        graphics.Flush();
        this.pictureBox3.Refresh();
      }
    }
  }

  private void button1_Click_1(object sender, EventArgs e)
  {
  }

  private void timer8_Tick(object sender, EventArgs e)
  {
    try
    {
      this.serialPort1.Close();
    }
    catch
    {
    }
  }

  private void button1_Click_2(object sender, EventArgs e) => this.Connect_Dev();

  private void button2_Click_1(object sender, EventArgs e)
  {
    ++this.Test_Status;
    if (this.Test_Status > 6)
      this.Test_Status = 0;
    this.timer2.Interval = 200;
    this.timer3.Interval = 100;
  }

  private void groupBox1_Enter(object sender, EventArgs e)
  {
  }

  private void button6_Click(object sender, EventArgs e)
  {
    Process.Start("https://www.coolleo.com");
  }

  public static bool SetMeStart(bool onOff)
  {
    string moduleName = Process.GetCurrentProcess().MainModule.ModuleName;
    string fileName = Process.GetCurrentProcess().MainModule.FileName;
    return Form1.SetAutoStart(onOff, moduleName, fileName);
  }

  public static bool SetAutoStart(bool onOff, string appName, string appPath)
  {
    bool flag = true;
    if (!Form1.IsExistKey(appName) & onOff)
      flag = Form1.SelfRunning(onOff, appName, appPath);
    else if (Form1.IsExistKey(appName) && !onOff)
      flag = Form1.SelfRunning(onOff, appName, appPath);
    return flag;
  }

  private void timer7_Tick(object sender, EventArgs e)
  {
  }

  private static bool IsExistKey(string keyName)
  {
    try
    {
      bool flag = false;
      RegistryKey localMachine = Registry.LocalMachine;
      foreach (string valueName in (localMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true) ?? localMachine.CreateSubKey("SOFTWARE").CreateSubKey("Microsoft").CreateSubKey("Windows").CreateSubKey("CurrentVersion").CreateSubKey("Run")).GetValueNames())
      {
        if (valueName.ToUpper() == keyName.ToUpper())
          return true;
      }
      return flag;
    }
    catch
    {
      return false;
    }
  }

  private static bool SelfRunning(bool isStart, string exeName, string path)
  {
    try
    {
      RegistryKey localMachine = Registry.LocalMachine;
      RegistryKey registryKey = localMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
      if (registryKey == null)
        localMachine.CreateSubKey("SOFTWARE//Microsoft//Windows//CurrentVersion//Run");
      if (isStart)
      {
        registryKey.SetValue(exeName, (object) path);
        registryKey.Close();
      }
      else
      {
        foreach (string valueName in registryKey.GetValueNames())
        {
          if (valueName.ToUpper() == exeName.ToUpper())
          {
            registryKey.DeleteValue(exeName);
            registryKey.Close();
          }
        }
      }
    }
    catch (Exception ex)
    {
      string message = ex.Message;
      return false;
    }
    return true;
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing)
    {
      try
      {
        SystemEvents.PowerModeChanged -= new PowerModeChangedEventHandler(this.OnPowerModeChanged);
      }
      catch
      {
      }
      if (this.components != null)
        this.components.Dispose();
    }
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.components = (IContainer) new System.ComponentModel.Container();
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (Form1));
    this.serialPort1 = new SerialPort(this.components);
    this.serialPort2 = new SerialPort(this.components);
    this.serialPort3 = new SerialPort(this.components);
    this.serialPort4 = new SerialPort(this.components);
    this.serialPort5 = new SerialPort(this.components);
    this.timer1 = new Timer(this.components);
    this.timer2 = new Timer(this.components);
    this.timer3 = new Timer(this.components);
    this.timer4 = new Timer(this.components);
    this.timer5 = new Timer(this.components);
    this.timer6 = new Timer(this.components);
    this.contextMenuStrip1 = new ContextMenuStrip(this.components);
    this.toolStripMenuItem1 = new ToolStripMenuItem();
    this.toolStripMenuItem2 = new ToolStripMenuItem();
    this.toolStripMenuItem4 = new ToolStripMenuItem();
    this.toolStripMenuItem5 = new ToolStripMenuItem();
    this.toolStripMenuItem6 = new ToolStripMenuItem();
    this.toolStripMenuItem7 = new ToolStripMenuItem();
    this.toolStripMenuItem8 = new ToolStripMenuItem();
    this.toolStripMenuItem9 = new ToolStripMenuItem();
    this.toolStripMenuItem10 = new ToolStripMenuItem();
    this.toolStripMenuItem11 = new ToolStripMenuItem();
    this.toolStripMenuItem12 = new ToolStripMenuItem();
    this.toolStripMenuItem3 = new ToolStripMenuItem();
    this.notifyIcon1 = new NotifyIcon(this.components);
    this.comboBox2 = new ComboBox();
    this.comboBox3 = new ComboBox();
    this.comboBox4 = new ComboBox();
    this.label1 = new Label();
    this.label2 = new Label();
    this.label3 = new Label();
    this.label4 = new Label();
    this.label5 = new Label();
    this.richTextBox1 = new RichTextBox();
    this.label6 = new Label();
    this.label7 = new Label();
    this.checkBox1 = new CheckBox();
    this.label10 = new Label();
    this.groupBox1 = new GroupBox();
    this.label11 = new Label();
    this.label12 = new Label();
    this.label14 = new Label();
    this.label15 = new Label();
    this.label16 = new Label();
    this.timer7 = new Timer(this.components);
    this.label13 = new Label();
    this.label8 = new Label();
    this.label9 = new Label();
    this.label17 = new Label();
    this.label18 = new Label();
    this.pictureBox3 = new PictureBox();
    this.timer8 = new Timer(this.components);
    this.button1 = new Button();
    this.button2 = new Button();
    this.contextMenuStrip1.SuspendLayout();
    this.groupBox1.SuspendLayout();
    ((ISupportInitialize) this.pictureBox3).BeginInit();
    this.SuspendLayout();
    this.serialPort1.DataReceived += new SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
    this.timer1.Interval = 200;
    this.timer1.Tick += new EventHandler(this.timer1_Tick);
    this.timer2.Enabled = true;
    this.timer2.Interval = 1000;
    this.timer2.Tick += new EventHandler(this.timer2_Tick);
    this.timer3.Interval = 500;
    this.timer3.Tick += new EventHandler(this.timer3_Tick);
    this.timer4.Interval = 1000;
    this.timer4.Tick += new EventHandler(this.timer4_Tick);
    this.timer5.Enabled = true;
    this.timer5.Interval = 2000;
    this.timer5.Tick += new EventHandler(this.timer5_Tick);
    this.timer6.Enabled = true;
    this.timer6.Interval = 5000;
    this.timer6.Tick += new EventHandler(this.timer6_Tick);
    this.contextMenuStrip1.ImageScalingSize = new Size(24, 24);
    this.contextMenuStrip1.Items.AddRange(new ToolStripItem[7]
    {
      (ToolStripItem) this.toolStripMenuItem1,
      (ToolStripItem) this.toolStripMenuItem2,
      (ToolStripItem) this.toolStripMenuItem4,
      (ToolStripItem) this.toolStripMenuItem8,
      (ToolStripItem) this.toolStripMenuItem11,
      (ToolStripItem) this.toolStripMenuItem12,
      (ToolStripItem) this.toolStripMenuItem3
    });
    this.contextMenuStrip1.Name = "contextMenuStrip1";
    this.contextMenuStrip1.Size = new Size(196, 214);
    this.toolStripMenuItem1.Name = "toolStripMenuItem1";
    this.toolStripMenuItem1.Size = new Size(195, 30);
    this.toolStripMenuItem1.Text = "Show Form";
    this.toolStripMenuItem1.Click += new EventHandler(this.toolStripMenuItem1_Click);
    this.toolStripMenuItem2.Name = "toolStripMenuItem2";
    this.toolStripMenuItem2.Size = new Size(195, 30);
    this.toolStripMenuItem2.Text = "Hide Form";
    this.toolStripMenuItem2.Click += new EventHandler(this.toolStripMenuItem2_Click);
    this.toolStripMenuItem4.DropDownItems.AddRange(new ToolStripItem[3]
    {
      (ToolStripItem) this.toolStripMenuItem5,
      (ToolStripItem) this.toolStripMenuItem6,
      (ToolStripItem) this.toolStripMenuItem7
    });
    this.toolStripMenuItem4.Name = "toolStripMenuItem4";
    this.toolStripMenuItem4.Size = new Size(195, 30);
    this.toolStripMenuItem4.Text = "DisplaySelect";
    this.toolStripMenuItem5.Name = "toolStripMenuItem5";
    this.toolStripMenuItem5.Size = new Size(285, 34);
    this.toolStripMenuItem5.Text = "toolStripMenuItem5";
    this.toolStripMenuItem5.Click += new EventHandler(this.toolStripMenuItem5_Click);
    this.toolStripMenuItem6.Name = "toolStripMenuItem6";
    this.toolStripMenuItem6.Size = new Size(285, 34);
    this.toolStripMenuItem6.Text = "toolStripMenuItem6";
    this.toolStripMenuItem6.Click += new EventHandler(this.toolStripMenuItem6_Click);
    this.toolStripMenuItem7.Name = "toolStripMenuItem7";
    this.toolStripMenuItem7.Size = new Size(285, 34);
    this.toolStripMenuItem7.Text = "toolStripMenuItem7";
    this.toolStripMenuItem7.Click += new EventHandler(this.toolStripMenuItem7_Click);
    this.toolStripMenuItem8.DropDownItems.AddRange(new ToolStripItem[2]
    {
      (ToolStripItem) this.toolStripMenuItem9,
      (ToolStripItem) this.toolStripMenuItem10
    });
    this.toolStripMenuItem8.Name = "toolStripMenuItem8";
    this.toolStripMenuItem8.Size = new Size(195, 30);
    this.toolStripMenuItem8.Text = "Language";
    this.toolStripMenuItem9.Name = "toolStripMenuItem9";
    this.toolStripMenuItem9.Size = new Size(296, 34);
    this.toolStripMenuItem9.Text = "toolStripMenuItem9";
    this.toolStripMenuItem9.Click += new EventHandler(this.toolStripMenuItem9_Click);
    this.toolStripMenuItem10.Name = "toolStripMenuItem10";
    this.toolStripMenuItem10.Size = new Size(296, 34);
    this.toolStripMenuItem10.Text = "toolStripMenuItem10";
    this.toolStripMenuItem10.Click += new EventHandler(this.toolStripMenuItem10_Click);
    this.toolStripMenuItem11.Name = "toolStripMenuItem11";
    this.toolStripMenuItem11.Size = new Size(195, 30);
    this.toolStripMenuItem11.Text = "About";
    this.toolStripMenuItem11.Visible = false;
    this.toolStripMenuItem11.Click += new EventHandler(this.toolStripMenuItem11_Click);
    this.toolStripMenuItem12.Name = "toolStripMenuItem12";
    this.toolStripMenuItem12.Size = new Size(195, 30);
    this.toolStripMenuItem12.Text = "Reboot";
    this.toolStripMenuItem12.Click += new EventHandler(this.toolStripMenuItem12_Click);
    this.toolStripMenuItem3.Name = "toolStripMenuItem3";
    this.toolStripMenuItem3.Size = new Size(195, 30);
    this.toolStripMenuItem3.Text = "Exit";
    this.toolStripMenuItem3.Click += new EventHandler(this.toolStripMenuItem3_Click);
    this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
    // this.notifyIcon1.Icon = (Icon) componentResourceManager.GetObject("notifyIcon1.Icon");
    this.notifyIcon1.Text = "JL Digital";
    this.notifyIcon1.Visible = true;
    this.notifyIcon1.MouseDoubleClick += new MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
    this.comboBox2.BackColor = System.Drawing.Color.White;
    this.comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
    this.comboBox2.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.comboBox2.ForeColor = System.Drawing.Color.Black;
    this.comboBox2.FormattingEnabled = true;
    this.comboBox2.Location = new Point(174, 164);
    this.comboBox2.Margin = new Padding(4);
    this.comboBox2.Name = "comboBox2";
    this.comboBox2.Size = new Size(151, 33);
    this.comboBox2.TabIndex = 2;
    this.comboBox3.BackColor = System.Drawing.Color.White;
    this.comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
    this.comboBox3.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.comboBox3.ForeColor = System.Drawing.Color.Black;
    this.comboBox3.FormattingEnabled = true;
    this.comboBox3.Location = new Point(174, 105);
    this.comboBox3.Margin = new Padding(4);
    this.comboBox3.Name = "comboBox3";
    this.comboBox3.Size = new Size(282, 33);
    this.comboBox3.TabIndex = 3;
    this.comboBox3.SelectedIndexChanged += new EventHandler(this.comboBox3_SelectedIndexChanged);
    this.comboBox4.BackColor = System.Drawing.Color.White;
    this.comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
    this.comboBox4.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.comboBox4.ForeColor = System.Drawing.Color.Black;
    this.comboBox4.FormattingEnabled = true;
    this.comboBox4.Location = new Point(174, 38);
    this.comboBox4.Margin = new Padding(4);
    this.comboBox4.Name = "comboBox4";
    this.comboBox4.Size = new Size(282, 33);
    this.comboBox4.TabIndex = 4;
    this.comboBox4.SelectedIndexChanged += new EventHandler(this.comboBox4_SelectedIndexChanged);
    this.label1.AutoSize = true;
    this.label1.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label1.ForeColor = System.Drawing.Color.Black;
    this.label1.Location = new Point(12, 168);
    this.label1.Margin = new Padding(4, 0, 4, 0);
    this.label1.Name = "label1";
    this.label1.Size = new Size(102, 25);
    this.label1.TabIndex = 17;
    this.label1.Text = "亮      度";
    this.label2.AutoSize = true;
    this.label2.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label2.ForeColor = System.Drawing.Color.Black;
    this.label2.Location = new Point(12, 110);
    this.label2.Margin = new Padding(4, 0, 4, 0);
    this.label2.Name = "label2";
    this.label2.Size = new Size(129, 25);
    this.label2.TabIndex = 18;
    this.label2.Text = "切 换 时 间";
    this.label3.AutoSize = true;
    this.label3.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label3.ForeColor = System.Drawing.Color.Black;
    this.label3.Location = new Point(74, 405);
    this.label3.Margin = new Padding(4, 0, 4, 0);
    this.label3.Name = "label3";
    this.label3.Size = new Size(73, 25);
    this.label3.TabIndex = 19;
    this.label3.Text = "label3";
    this.label4.AutoSize = true;
    this.label4.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label4.ForeColor = System.Drawing.Color.Black;
    this.label4.Location = new Point(240 /*0xF0*/, 406);
    this.label4.Margin = new Padding(4, 0, 4, 0);
    this.label4.Name = "label4";
    this.label4.Size = new Size(73, 25);
    this.label4.TabIndex = 20;
    this.label4.Text = "label4";
    this.label5.AutoSize = true;
    this.label5.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label5.ForeColor = System.Drawing.Color.Black;
    this.label5.Location = new Point(9, 44);
    this.label5.Margin = new Padding(4, 0, 4, 0);
    this.label5.Name = "label5";
    this.label5.Size = new Size(129, 25);
    this.label5.TabIndex = 21;
    this.label5.Text = "显 示 内 容";
    this.richTextBox1.Location = new Point(874, 18);
    this.richTextBox1.Margin = new Padding(4);
    this.richTextBox1.Name = "richTextBox1";
    this.richTextBox1.Size = new Size(570, 654);
    this.richTextBox1.TabIndex = 22;
    this.richTextBox1.Text = "";
    this.richTextBox1.Visible = false;
    this.label6.AutoSize = true;
    this.label6.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.label6.ForeColor = System.Drawing.Color.Black;
    this.label6.Location = new Point(26, 446);
    this.label6.Margin = new Padding(4, 0, 4, 0);
    this.label6.Name = "label6";
    this.label6.Size = new Size(131, 52);
    this.label6.TabIndex = 23;
    this.label6.Text = "130℃";
    this.label6.TextAlign = ContentAlignment.MiddleRight;
    this.label7.AutoSize = true;
    this.label7.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.label7.ForeColor = System.Drawing.Color.Black;
    this.label7.Location = new Point(201, 446);
    this.label7.Margin = new Padding(4, 0, 4, 0);
    this.label7.Name = "label7";
    this.label7.Size = new Size(133, 52);
    this.label7.TabIndex = 24;
    this.label7.Text = "100%";
    this.label7.TextAlign = ContentAlignment.MiddleRight;
    this.checkBox1.AutoSize = true;
    this.checkBox1.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.checkBox1.ForeColor = System.Drawing.Color.Black;
    this.checkBox1.Location = new Point(16 /*0x10*/, 220);
    this.checkBox1.Margin = new Padding(4);
    this.checkBox1.Name = "checkBox1";
    this.checkBox1.Size = new Size(134, 29);
    this.checkBox1.TabIndex = 26;
    this.checkBox1.Text = "开机启动";
    this.checkBox1.UseVisualStyleBackColor = true;
    this.checkBox1.CheckedChanged += new EventHandler(this.checkBox1_CheckedChanged);
    this.label10.AutoSize = true;
    this.label10.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label10.ForeColor = SystemColors.ButtonHighlight;
    this.label10.Location = new Point(-78, 531);
    this.label10.Margin = new Padding(4, 0, 4, 0);
    this.label10.Name = "label10";
    this.label10.Size = new Size(164, 21);
    this.label10.TabIndex = 30;
    this.label10.Text = "DeviceConnect:";
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.label5);
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.comboBox2);
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.comboBox3);
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.comboBox4);
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.label2);
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.label1);
    this.groupBox1.Controls.Add((System.Windows.Forms.Control) this.checkBox1);
    this.groupBox1.FlatStyle = FlatStyle.Popup;
    this.groupBox1.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.groupBox1.ForeColor = System.Drawing.Color.Black;
    this.groupBox1.Location = new Point(10, 506);
    this.groupBox1.Margin = new Padding(4);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Padding = new Padding(4);
    this.groupBox1.Size = new Size(782, 274);
    this.groupBox1.TabIndex = 33;
    this.groupBox1.TabStop = false;
    this.groupBox1.Text = "设置";
    this.groupBox1.Enter += new EventHandler(this.groupBox1_Enter);
    this.label11.AutoSize = true;
    this.label11.Font = new Font("宋体", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label11.ForeColor = System.Drawing.Color.Black;
    // this.label11.Image = (Image) componentResourceManager.GetObject("label11.Image");
    this.label11.Location = new Point(26, 405);
    this.label11.Margin = new Padding(4, 0, 4, 0);
    this.label11.Name = "label11";
    this.label11.Size = new Size(46, 24);
    this.label11.TabIndex = 35;
    this.label11.Text = "   ";
    this.label12.AutoSize = true;
    this.label12.Font = new Font("宋体", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label12.ForeColor = System.Drawing.Color.Black;
    // this.label12.Image = (Image) componentResourceManager.GetObject("label12.Image");
    this.label12.Location = new Point(200, 406);
    this.label12.Margin = new Padding(4, 0, 4, 0);
    this.label12.Name = "label12";
    this.label12.Size = new Size(46, 24);
    this.label12.TabIndex = 36;
    this.label12.Text = "   ";
    this.label14.AutoSize = true;
    this.label14.Font = new Font("宋体", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label14.ForeColor = System.Drawing.Color.Black;
    // this.label14.Image = (Image) componentResourceManager.GetObject("label14.Image");
    this.label14.Location = new Point(374, 406);
    this.label14.Margin = new Padding(4, 0, 4, 0);
    this.label14.Name = "label14";
    this.label14.Size = new Size(46, 24);
    this.label14.TabIndex = 40;
    this.label14.Text = "   ";
    this.label15.AutoSize = true;
    this.label15.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.label15.ForeColor = System.Drawing.Color.Black;
    this.label15.Location = new Point(378, 446);
    this.label15.Margin = new Padding(4, 0, 4, 0);
    this.label15.Name = "label15";
    this.label15.Size = new Size(170, 52);
    this.label15.TabIndex = 39;
    this.label15.Text = "4.0GHz";
    this.label15.TextAlign = ContentAlignment.MiddleRight;
    this.label16.AutoSize = true;
    this.label16.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label16.ForeColor = System.Drawing.Color.Black;
    this.label16.Location = new Point(416, 406);
    this.label16.Margin = new Padding(4, 0, 4, 0);
    this.label16.Name = "label16";
    this.label16.Size = new Size(170, 25);
    this.label16.TabIndex = 38;
    this.label16.Text = "CPU Clock GHz";
    this.timer7.Interval = 1000;
    this.timer7.Tick += new EventHandler(this.timer7_Tick);
    this.label13.AutoSize = true;
    this.label13.Font = new Font("宋体", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label13.ForeColor = System.Drawing.Color.Black;
    // this.label13.Image = (Image) componentResourceManager.GetObject("label13.Image");
    this.label13.Location = new Point(602, 406);
    this.label13.Margin = new Padding(4, 0, 4, 0);
    this.label13.Name = "label13";
    this.label13.Size = new Size(46, 24);
    this.label13.TabIndex = 37;
    this.label13.Text = "   ";
    this.label8.AutoSize = true;
    this.label8.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label8.ForeColor = System.Drawing.Color.Black;
    this.label8.Location = new Point(644, 408);
    this.label8.Margin = new Padding(4, 0, 4, 0);
    this.label8.Name = "label8";
    this.label8.Size = new Size((int) sbyte.MaxValue, 25);
    this.label8.TabIndex = 28;
    this.label8.Text = "CPU Power";
    this.label9.AutoSize = true;
    this.label9.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.label9.ForeColor = System.Drawing.Color.Black;
    this.label9.Location = new Point(590, 446);
    this.label9.Margin = new Padding(4, 0, 4, 0);
    this.label9.Name = "label9";
    this.label9.Size = new Size(88, 52);
    this.label9.TabIndex = 29;
    this.label9.Text = "1W";
    this.label9.TextAlign = ContentAlignment.MiddleRight;
    this.label17.AutoSize = true;
    this.label17.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label17.ForeColor = System.Drawing.Color.Black;
    this.label17.Location = new Point(18, 794);
    this.label17.Margin = new Padding(4, 0, 4, 0);
    this.label17.Name = "label17";
    this.label17.Size = new Size(162, 25);
    this.label17.TabIndex = 27;
    this.label17.Text = "连  接  设  备 :";
    this.label18.AutoSize = true;
    this.label18.BackColor = System.Drawing.Color.Silver;
    this.label18.Font = new Font("等线", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 134);
    this.label18.ForeColor = System.Drawing.Color.Black;
    this.label18.Location = new Point(200, 794);
    this.label18.Margin = new Padding(4, 0, 4, 0);
    this.label18.Name = "label18";
    this.label18.Size = new Size(19, 25);
    this.label18.TabIndex = 43;
    this.label18.Text = " ";
    this.pictureBox3.BackColor = System.Drawing.Color.Black;
    this.pictureBox3.Location = new Point(0, 0);
    this.pictureBox3.Margin = new Padding(4);
    this.pictureBox3.Name = "pictureBox3";
    this.pictureBox3.Size = new Size(810, 390);
    this.pictureBox3.TabIndex = 46;
    this.pictureBox3.TabStop = false;
    this.timer8.Interval = 500;
    this.timer8.Tick += new EventHandler(this.timer8_Tick);
    this.button1.Location = new Point(874, 718);
    this.button1.Margin = new Padding(4);
    this.button1.Name = "button1";
    this.button1.Size = new Size(171, 80 /*0x50*/);
    this.button1.TabIndex = 47;
    this.button1.Text = "连接设备";
    this.button1.UseVisualStyleBackColor = true;
    this.button1.Visible = false;
    this.button1.Click += new EventHandler(this.button1_Click_2);
    this.button2.Location = new Point(1138, 718);
    this.button2.Margin = new Padding(4);
    this.button2.Name = "button2";
    this.button2.Size = new Size(171, 80 /*0x50*/);
    this.button2.TabIndex = 48 /*0x30*/;
    this.button2.Text = "测试";
    this.button2.UseVisualStyleBackColor = true;
    this.button2.Visible = false;
    this.button2.Click += new EventHandler(this.button2_Click_1);
    this.AutoScaleDimensions = new SizeF(9f, 18f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.BackColor = SystemColors.Menu;
    this.ClientSize = new Size(2360, 842);
    this.Controls.Add((System.Windows.Forms.Control) this.button2);
    this.Controls.Add((System.Windows.Forms.Control) this.button1);
    this.Controls.Add((System.Windows.Forms.Control) this.pictureBox3);
    this.Controls.Add((System.Windows.Forms.Control) this.label18);
    this.Controls.Add((System.Windows.Forms.Control) this.label6);
    this.Controls.Add((System.Windows.Forms.Control) this.label17);
    this.Controls.Add((System.Windows.Forms.Control) this.label3);
    this.Controls.Add((System.Windows.Forms.Control) this.label13);
    this.Controls.Add((System.Windows.Forms.Control) this.label14);
    this.Controls.Add((System.Windows.Forms.Control) this.groupBox1);
    this.Controls.Add((System.Windows.Forms.Control) this.label9);
    this.Controls.Add((System.Windows.Forms.Control) this.label10);
    this.Controls.Add((System.Windows.Forms.Control) this.label4);
    this.Controls.Add((System.Windows.Forms.Control) this.richTextBox1);
    this.Controls.Add((System.Windows.Forms.Control) this.label15);
    this.Controls.Add((System.Windows.Forms.Control) this.label12);
    this.Controls.Add((System.Windows.Forms.Control) this.label7);
    this.Controls.Add((System.Windows.Forms.Control) this.label11);
    this.Controls.Add((System.Windows.Forms.Control) this.label8);
    this.Controls.Add((System.Windows.Forms.Control) this.label16);
    this.ForeColor = System.Drawing.Color.Black;
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    // this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.Margin = new Padding(4);
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (Form1);
    this.Opacity = 0.0;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = "JL Digital";
    this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing_1);
    this.FormClosed += new FormClosedEventHandler(this.Form1_FormClosed_1);
    this.Load += new EventHandler(this.Form1_Load);
    this.Shown += new EventHandler(this.Form1_Shown);
    this.contextMenuStrip1.ResumeLayout(false);
    this.groupBox1.ResumeLayout(false);
    this.groupBox1.PerformLayout();
    ((ISupportInitialize) this.pictureBox3).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  public class UpdateVisitor : IVisitor
  {
    public void VisitComputer(IComputer computer) => computer.Traverse((IVisitor) this);

    public void VisitHardware(IHardware hardware)
    {
      hardware.Update();
      foreach (IElement element in hardware.SubHardware)
        element.Accept((IVisitor) this);
    }

    public void VisitSensor(ISensor sensor)
    {
    }

    public void VisitParameter(IParameter parameter)
    {
    }
  }

  private enum HardwareEnum
  {
    Win32_Processor,
    Win32_PhysicalMemory,
    Win32_Keyboard,
    Win32_PointingDevice,
    Win32_FloppyDrive,
    Win32_DiskDrive,
    Win32_CDROMDrive,
    Win32_BaseBoard,
    Win32_BIOS,
    Win32_ParallelPort,
    Win32_SerialPort,
    Win32_SerialPortConfiguration,
    Win32_SoundDevice,
    Win32_SystemSlot,
    Win32_USBController,
    Win32_NetworkAdapter,
    Win32_NetworkAdapterConfiguration,
    Win32_Printer,
    Win32_PrinterConfiguration,
    Win32_PrintJob,
    Win32_TCPIPPrinterPort,
    Win32_POTSModem,
    Win32_POTSModemToSerialPort,
    Win32_DesktopMonitor,
    Win32_DisplayConfiguration,
    Win32_DisplayControllerConfiguration,
    Win32_VideoController,
    Win32_VideoSettings,
    Win32_TimeZone,
    Win32_SystemDriver,
    Win32_DiskPartition,
    Win32_LogicalDisk,
    Win32_LogicalDiskToPartition,
    Win32_LogicalMemoryConfiguration,
    Win32_PageFile,
    Win32_PageFileSetting,
    Win32_BootConfiguration,
    Win32_ComputerSystem,
    Win32_OperatingSystem,
    Win32_StartupCommand,
    Win32_Service,
    Win32_Group,
    Win32_GroupUser,
    Win32_UserAccount,
    Win32_Process,
    Win32_Thread,
    Win32_Share,
    Win32_NetworkClient,
    Win32_NetworkProtocol,
    Win32_PnPEntity,
  }

  public class Temperature
  {
    public double CurrentValue { get; set; }

    public string InstanceName { get; set; }

    public static List<Form1.Temperature> Temperatures
    {
      get
      {
        List<Form1.Temperature> temperatures = new List<Form1.Temperature>();
        foreach (ManagementObject managementObject in new ManagementObjectSearcher("root\\WMI", "SELECT * FROM MSAcpi_ThermalZoneTemperature").Get())
        {
          double num = (Convert.ToDouble(managementObject["CurrentTemperature"].ToString()) - 2732.0) / 10.0;
          temperatures.Add(new Form1.Temperature()
          {
            CurrentValue = num,
            InstanceName = managementObject["InstanceName"].ToString()
          });
        }
        return temperatures;
      }
    }

    public override string ToString() => $"{this.InstanceName}: {this.CurrentValue}℃";
  }
}
