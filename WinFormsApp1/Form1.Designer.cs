namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            button1 = new Button();
            label1 = new Label();
            comboBox1 = new ComboBox();
            txtSend = new TextBox();
            btnSend = new Button();
            textBox1 = new TextBox();
            chkLED = new CheckBox();
            button2 = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox3 = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            label3 = new Label();
            timertext = new TextBox();
            checkBox1 = new CheckBox();
            trackBar1 = new TrackBar();
            track1_text = new TextBox();
            progressBar1 = new ProgressBar();
            comboBox2 = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(136, 400);
            button1.Name = "button1";
            button1.Size = new Size(113, 34);
            button1.TabIndex = 0;
            button1.Text = "建立连接";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 110);
            label1.Name = "label1";
            label1.Size = new Size(82, 24);
            label1.TabIndex = 1;
            label1.Text = "串口号：";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(148, 107);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 32);
            comboBox1.TabIndex = 2;
            // 
            // txtSend
            // 
            txtSend.Location = new Point(353, 203);
            txtSend.Name = "txtSend";
            txtSend.Size = new Size(67, 30);
            txtSend.TabIndex = 3;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(440, 203);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(112, 34);
            btnSend.TabIndex = 4;
            btnSend.Text = "发送";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(353, 284);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 30);
            textBox1.TabIndex = 5;
            // 
            // chkLED
            // 
            chkLED.AutoSize = true;
            chkLED.Location = new Point(484, 406);
            chkLED.Name = "chkLED";
            chkLED.Size = new Size(105, 28);
            chkLED.TabIndex = 6;
            chkLED.Tag = "";
            chkLED.Text = "控制LED";
            chkLED.UseVisualStyleBackColor = true;
            chkLED.CheckedChanged += chkLED_CheckedChanged;
            // 
            // button2
            // 
            button2.Location = new Point(722, 600);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 7;
            button2.Text = "平方值";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(557, 602);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 30);
            textBox2.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(557, 559);
            label2.Name = "label2";
            label2.Size = new Size(59, 24);
            label2.TabIndex = 9;
            label2.Text = "结果=";
            label2.Click += label2_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(622, 556);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 30);
            textBox3.TabIndex = 10;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 605);
            label3.Name = "label3";
            label3.Size = new Size(64, 24);
            label3.TabIndex = 11;
            label3.Text = "计时：";
            // 
            // timertext
            // 
            timertext.Location = new Point(94, 605);
            timertext.Name = "timertext";
            timertext.Size = new Size(150, 30);
            timertext.TabIndex = 12;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(265, 606);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(90, 28);
            checkBox1.TabIndex = 13;
            checkBox1.Text = "定时器";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(380, 22);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(236, 69);
            trackBar1.TabIndex = 14;
            trackBar1.ValueChanged += trackBar1_ValueChanged;
            // 
            // track1_text
            // 
            track1_text.Location = new Point(622, 22);
            track1_text.Name = "track1_text";
            track1_text.Size = new Size(150, 30);
            track1_text.TabIndex = 15;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(420, 87);
            progressBar1.MarqueeAnimationSpeed = 10;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(169, 38);
            progressBar1.TabIndex = 16;
            progressBar1.Click += progressBar1_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "1.20", "2.40", "3.60", "4.80", "5.100" });
            comboBox2.Location = new Point(622, 93);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(182, 32);
            comboBox2.TabIndex = 17;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(654, 285);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(180, 30);
            numericUpDown1.TabIndex = 18;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(14, 42);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(149, 28);
            radioButton1.TabIndex = 19;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(14, 87);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(149, 28);
            radioButton2.TabIndex = 20;
            radioButton2.TabStop = true;
            radioButton2.Text = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Location = new Point(24, 203);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 150);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 661);
            Controls.Add(groupBox1);
            Controls.Add(numericUpDown1);
            Controls.Add(comboBox2);
            Controls.Add(progressBar1);
            Controls.Add(track1_text);
            Controls.Add(trackBar1);
            Controls.Add(checkBox1);
            Controls.Add(timertext);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(chkLED);
            Controls.Add(textBox1);
            Controls.Add(btnSend);
            Controls.Add(txtSend);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private ComboBox comboBox1;
        private TextBox txtSend;
        private Button btnSend;
        private TextBox textBox1;
        private CheckBox chkLED;
        private Button button2;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox3;
        private System.Windows.Forms.Timer timer1;
        private Label label3;
        private TextBox timertext;
        private CheckBox checkBox1;
        private TrackBar trackBar1;
        private TextBox track1_text;
        private ProgressBar progressBar1;
        private ComboBox comboBox2;
        private NumericUpDown numericUpDown1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private GroupBox groupBox1;
    }
}
