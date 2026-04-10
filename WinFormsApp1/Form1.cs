using System;
using System.IO.Ports; // 这样写代码时就不用写一长串前缀了
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // 1. 在这里定义串口对象（相当于全局变量）
        SerialPort serialPort1 = new SerialPort();

        public Form1()
        {
            InitializeComponent();
        }

        // 2. 窗体加载时的初始化（相当于 STM32 的 System_Init）
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // 扫描串口并添加到下拉框
                string[] ports = SerialPort.GetPortNames();
                comboBox1.Items.AddRange(ports);

                if (ports.Length > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("初始化失败: " + ex.Message);
            }
            serialPort1.DataReceived += serialPort1_DataReceived;


            track1_text.Text = $"当前数值: {trackBar1.Value}";
            progressBar1.Value = trackBar1.Value;
        }

        // 3. 按钮点击事件
        private void button1_Click(object sender, EventArgs e)
        {
            // 如果串口现在是关着的
            if (!serialPort1.IsOpen)
            {
                try
                {
                    // 1. 设置要打开哪一个串口（从下拉框里拿用户选的名字）
                    serialPort1.PortName = comboBox1.Text;

                    // 2. 设置波特率（先写死，以后再改）
                    serialPort1.BaudRate = 115200;

                    // 3. 敲门，开启通信
                    serialPort1.Open();

                    button1.Text = "断开连接";
                    button1.BackColor = System.Drawing.Color.Green; // 变绿，直观！
                }
                catch (Exception ex)
                {
                    MessageBox.Show("串口被占用或不存在：" + ex.Message);
                }
            }
            else
            {
                // 如果是开着的，那就关掉
                serialPort1.Close();
                button1.Text = "建立连接";
                button1.BackColor = System.Drawing.Color.Transparent;
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                // 把输入框里的字符串发出去
                serialPort1.Write(txtSend.Text);
            }
        }
        // 3. 这就是那个“接收中断”函数
        // 当串口收到数据时，电脑会自动跳进这个函数跑一遍
        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // 读取缓冲区的所有内容
            string data = serialPort1.ReadExisting();

            // 跨线程更新 UI（记住这个 Invoke，这是为了防止界面崩溃）
            this.Invoke(new Action(() =>
            {
                textBox1.AppendText(data);
                // 核心代码：将光标移到最后，并滚动到光标处
                textBox1.SelectionStart = textBox1.Text.Length;
                textBox1.ScrollToCaret();
            }));
        }


        private void chkLED_CheckedChanged(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                // 按照协议打包数据
                byte[] frame = new byte[4];
                frame[0] = 0xAA; // 帧头
                frame[1] = 0x01; // 指令：控灯

                // 根据勾选状态决定数据位
                frame[2] = (byte)(chkLED.Checked ? 0x01 : 0x00);

                frame[3] = 0x55; // 帧尾

                // 发送字节数组（这是最扎实的工业发法）
                serialPort1.Write(frame, 0, frame.Length);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string txt = textBox2.Text;// 从输入框拿字符串
                int num = int.Parse(txt); // 转成整数
                int result = num * num; // 算个平方
                MessageBox.Show($"输入的数是 {num}，它的平方是 {result}"); // 显示结果
                textBox3.Text = result.ToString(); // 把结果也显示在另一个输入框里
            }
            catch (Exception ex)
            {
                MessageBox.Show("请输入一个有效的整数: " + ex.Message);

            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        int time = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            time++;
            timertext.Text = $"已走过{time}秒";
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                timer1.Start();
            }
            else
            {
                timer1.Stop();
            }
        }



        // 1. 无论是鼠标拖动，还是代码修改，只要值变了，就执行这里
        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            // 统一在这里更新界面，再也不用抄两遍了
            track1_text.Text = $"当前数值: {trackBar1.Value}";
            progressBar1.Value = trackBar1.Value;
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                trackBar1.Value = 20;

            }
            else if (comboBox2.SelectedIndex == 1)
            {
                trackBar1.Value = 40;
            }
            else if (comboBox2.SelectedIndex == 2)
            {
                trackBar1.Value = 60;
            }
            else if (comboBox2.SelectedIndex == 3)
            {
                trackBar1.Value = 80;
            }
            else if (comboBox2.SelectedIndex == 4)
            {
                trackBar1.Value = 100;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

