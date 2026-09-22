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
            panel2 = new Panel();
            richTextBox_stats = new RichTextBox();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(32, 32, 32);
            panel2.Controls.Add(richTextBox_stats);
            panel2.Location = new Point(2, 2);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(150, 410);
            panel2.TabIndex = 2;
            // 
            // richTextBox_stats
            // 
            richTextBox_stats.BackColor = Color.FromArgb(32, 32, 32);
            richTextBox_stats.BorderStyle = BorderStyle.None;
            richTextBox_stats.Dock = DockStyle.Fill;
            richTextBox_stats.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            richTextBox_stats.ForeColor = Color.White;
            richTextBox_stats.Location = new Point(5, 5);
            richTextBox_stats.Name = "richTextBox_stats";
            richTextBox_stats.ReadOnly = true;
            richTextBox_stats.Size = new Size(140, 400);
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
            ForeColor = SystemColors.ControlText;
            Name = "Window";
            Text = "Form1";
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private RichTextBox richTextBox_stats;
    }
}
