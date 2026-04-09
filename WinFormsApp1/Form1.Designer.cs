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
            button1 = new Button();
            label1 = new Label();
            comboBox1 = new ComboBox();
            txtSend = new TextBox();
            btnSend = new Button();
            textBox1 = new TextBox();
            chkLED = new CheckBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(159, 541);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 0;
            button1.Text = "建立连接";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(101, 74);
            label1.Name = "label1";
            label1.Size = new Size(82, 24);
            label1.TabIndex = 1;
            label1.Text = "串口号：";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(200, 74);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 32);
            comboBox1.TabIndex = 2;
            // 
            // txtSend
            // 
            txtSend.Location = new Point(301, 203);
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
            textBox1.Location = new Point(330, 315);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 30);
            textBox1.TabIndex = 5;
            // 
            // chkLED
            // 
            chkLED.AutoSize = true;
            chkLED.Location = new Point(542, 391);
            chkLED.Name = "chkLED";
            chkLED.Size = new Size(105, 28);
            chkLED.TabIndex = 6;
            chkLED.Tag = "";
            chkLED.Text = "控制LED";
            chkLED.UseVisualStyleBackColor = true;
            chkLED.CheckedChanged += chkLED_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 661);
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
    }
}
