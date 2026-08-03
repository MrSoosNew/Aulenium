namespace App
{
    partial class Error
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button_ok = new Button();
            panel1 = new Panel();
            richTextBox_log = new RichTextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button_ok
            // 
            button_ok.Dock = DockStyle.Right;
            button_ok.Font = new Font("Consolas", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button_ok.Location = new Point(1109, 10);
            button_ok.Name = "button_ok";
            button_ok.Size = new Size(55, 30);
            button_ok.TabIndex = 1;
            button_ok.Text = "ОК";
            button_ok.UseVisualStyleBackColor = true;
            button_ok.Click += Button_ok_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(button_ok);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(10, 611);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 10, 0, 0);
            panel1.Size = new Size(1164, 40);
            panel1.TabIndex = 2;
            // 
            // richTextBox_log
            // 
            richTextBox_log.BackColor = Color.White;
            richTextBox_log.BorderStyle = BorderStyle.FixedSingle;
            richTextBox_log.Dock = DockStyle.Fill;
            richTextBox_log.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            richTextBox_log.ForeColor = Color.Black;
            richTextBox_log.Location = new Point(10, 10);
            richTextBox_log.Name = "richTextBox_log";
            richTextBox_log.ReadOnly = true;
            richTextBox_log.Size = new Size(1164, 601);
            richTextBox_log.TabIndex = 3;
            richTextBox_log.Text = "Ошибка";
            // 
            // Error
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 661);
            Controls.Add(richTextBox_log);
            Controls.Add(panel1);
            DoubleBuffered = true;
            MaximumSize = new Size(1200, 700);
            MinimumSize = new Size(1200, 700);
            Name = "Error";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Error";
            FormClosing += Error_FormClosing;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button button_ok;
        private Panel panel1;
        private RichTextBox richTextBox_log;
    }
}