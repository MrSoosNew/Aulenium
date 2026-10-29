namespace App.WorldEditor.Editor.Forms.Dialogs
{
    public class InputDialog : Form
    {
        private readonly TextBox textBox;
        private readonly Button okButton;
        private readonly Button cancelButton;

        public InputDialog()
        {
            Size = new Size(400, 180);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var label = new Label
            {
                Text = "",
                Location = new Point(20, 20),
                AutoSize = true
            };

            textBox = new TextBox
            {
                Location = new Point(20, 50),
                Width = 340
            };

            okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(200, 90),
                Width = 75
            };

            cancelButton = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Location = new Point(285, 90),
                Width = 75
            };

            AcceptButton = okButton;
            CancelButton = cancelButton;

            Controls.AddRange([label, textBox, okButton, cancelButton]);

            Tag = label;
        }

        public (bool Success, string Input) ShowDialog(string title, string prompt)
        {
            Text = title;
            if (Tag is Label label)
                label.Text = prompt;
            textBox.Clear();

            var result = ShowDialog();
            return (result == DialogResult.OK, textBox.Text);
        }
    }
}