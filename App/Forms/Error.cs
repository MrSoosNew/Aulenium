using Engine.Events;

namespace App
{
    public partial class Error : Form
    {
        public Error()
        {
            InitializeComponent();

            this.TopMost = true;

            richTextBox_log.Clear();
        }

        public void SetErrorData(SystemEvent systemEvent)
        {
            this.Text = systemEvent.Severity.ToString();

            string message = $"Обнаружена критическая ошибка!\n{systemEvent.ToString()}";

            richTextBox_log.Text = message;
        }

        public void AddErrorData(SystemEvent systemEvent)
        {
            this.Text = systemEvent.Severity.ToString();

            string message = $"Обнаружена критическая ошибка!\n{systemEvent.ToString()}";

            richTextBox_log.AppendText(message + Environment.NewLine);
        }

        private void Button_ok_Click(object sender, EventArgs e)
        {
            this.Close();
            Environment.Exit(1);
        }

        private void Error_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(1);
        }
    }
}