namespace App
{
    public partial class Error : Form
    {
        public Error()
        {
            InitializeComponent();

            TopMost = true;
            richTextBox_log.Clear();
        }

        public void SetErrorData(string errorText)
        {
            richTextBox_log.Text = $"Обнаружена критическая ошибка!\n{errorText}";
        }

        private void Button_ok_Click(object sender, EventArgs e)
        {
            Environment.Exit(1);
        }

        private void Error_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(1);
        }
    }
}