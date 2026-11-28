namespace LibraryApp.Forms;

partial class AuthorEditForm {
    private Label lblLastName, lblFirstName, lblBirthYear;
    private TextBox txtLastName, txtFirstName, txtBirthYear;
    private Button btnSave, btnCancel;

    private void InitializeComponent() {
        lblLastName = new Label { Text = "Фамилия:", Location = new Point(15, 20), AutoSize = true };
        lblFirstName = new Label { Text = "Имя:", Location = new Point(15, 60), AutoSize = true };
        lblBirthYear = new Label { Text = "Год рожд.:", Location = new Point(15, 100), AutoSize = true };

        txtLastName = new TextBox { Location = new Point(120, 17), Size = new Size(250, 24) };
        txtFirstName = new TextBox { Location = new Point(120, 57), Size = new Size(250, 24) };
        txtBirthYear = new TextBox { Location = new Point(120, 97), Size = new Size(100, 24) };

        btnSave = new Button();
        btnSave.Text = "Сохранить";
        btnSave.Location = new Point(120, 145);
        btnSave.Size = new Size(115, 32);
        btnSave.BackColor = Color.FromArgb(40, 167, 69);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnSave.Cursor = Cursors.Hand;

        btnCancel = new Button();
        btnCancel.Text = "Отмена";
        btnCancel.Location = new Point(255, 145);
        btnCancel.Size = new Size(115, 32);
        btnCancel.BackColor = Color.FromArgb(108, 117, 125);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnCancel.Cursor = Cursors.Hand;

        this.Text = "Автор";
        this.Size = new Size(410, 230);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        this.Controls.AddRange(new Control[] {
            lblLastName, lblFirstName, lblBirthYear,
            txtLastName, txtFirstName, txtBirthYear,
            btnSave, btnCancel
        });
    }
}
