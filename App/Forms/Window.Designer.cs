namespace App
{
    partial class Window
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
            richTextBox_log = new RichTextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            richTextBox_stats = new RichTextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // richTextBox_log
            // 
            richTextBox_log.BackColor = Color.FromArgb(32, 32, 32);
            richTextBox_log.BorderStyle = BorderStyle.None;
            richTextBox_log.Dock = DockStyle.Fill;
            richTextBox_log.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            richTextBox_log.ForeColor = Color.White;
            richTextBox_log.Location = new Point(5, 5);
            richTextBox_log.Name = "richTextBox_log";
            richTextBox_log.ReadOnly = true;
            richTextBox_log.Size = new Size(1254, 220);
            richTextBox_log.TabIndex = 0;
            richTextBox_log.Text = "Текст";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(32, 32, 32);
            panel1.Controls.Add(richTextBox_log);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 451);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(1264, 230);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(32, 32, 32);
            panel2.Controls.Add(richTextBox_stats);
            panel2.Location = new Point(2, 2);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(300, 80);
            panel2.TabIndex = 2;
            // 
            // richTextBox_stats
            // 
            richTextBox_stats.BackColor = Color.FromArgb(32, 32, 32);
            richTextBox_stats.BorderStyle = BorderStyle.None;
            richTextBox_stats.Dock = DockStyle.Fill;
            richTextBox_stats.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            richTextBox_stats.ForeColor = Color.White;
            richTextBox_stats.Location = new Point(5, 5);
            richTextBox_stats.Name = "richTextBox_stats";
            richTextBox_stats.ReadOnly = true;
            richTextBox_stats.Size = new Size(290, 70);
            richTextBox_stats.TabIndex = 0;
            richTextBox_stats.Text = "Текст";
            // 
            // Window
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1264, 681);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlText;
            Name = "Window";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private RichTextBox richTextBox_log;
        private Panel panel1;
        private Panel panel2;
        private RichTextBox richTextBox_stats;
    }
}
