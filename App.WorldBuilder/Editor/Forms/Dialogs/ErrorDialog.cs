namespace App.WorldEditor.Editor.Forms.Dialogs
{
    public class ErrorDialog : Form
    {
        private readonly RichTextBox logBox;
        private readonly Button okButton;

        public ErrorDialog()
        {
            Size = new Size(600, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            logBox = new RichTextBox
            {
                Location = new Point(20, 20),
                Size = new Size(540, 280),
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Consolas", 10f),
            };

            okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(485, 320),
                Width = 75,
            };

            AcceptButton = okButton;
            Controls.AddRange([logBox, okButton]);
        }

        public DialogResult ShowError(string message, string title = "Ошибка")
        {
            Text = title;
            logBox.Text = $"Обнаружена критическая ошибка!\n{message}";
            logBox.ForeColor = Color.Red;
            return ShowDialog();
        }

        public DialogResult ShowWarning(string message, string title = "Предупреждение")
        {
            Text = title;
            logBox.Text = message;
            logBox.ForeColor = Color.Yellow;
            return ShowDialog();
        }

        public DialogResult ShowInfo(string message, string title = "Информация")
        {
            Text = title;
            logBox.Text = message;
            logBox.ForeColor = Color.White;
            return ShowDialog();
        }
    }
}