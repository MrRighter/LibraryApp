namespace LibraryApp.Forms;

partial class AuthorsForm {
    private DataGridView dgvAuthors;
    private Button btnAdd, btnEdit, btnDelete, btnRefresh;
    private Label lblStatus;
    private Panel pnlButtons;

    private void InitializeComponent() {
        dgvAuthors = new DataGridView();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        lblStatus = new Label();
        pnlButtons = new Panel();

        this.Text = "Управление авторами";
        this.Size = new Size(750, 450);
        this.MinimumSize = new Size(600, 350);
        this.StartPosition = FormStartPosition.CenterParent;

        dgvAuthors.Dock = DockStyle.Fill;
        dgvAuthors.ReadOnly = true;
        dgvAuthors.AllowUserToAddRows = false;
        dgvAuthors.AllowUserToDeleteRows = false;
        dgvAuthors.MultiSelect = false;
        dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAuthors.RowHeadersVisible = false;
        dgvAuthors.BackgroundColor = Color.White;
        dgvAuthors.Font = new Font("Segoe UI", 9.5f);
        dgvAuthors.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgvAuthors.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

        pnlButtons.Dock = DockStyle.Bottom;
        pnlButtons.Height = 50;
        pnlButtons.Padding = new Padding(8, 8, 8, 8);

        SetupButton(btnAdd, "Добавить", new Point(8, 10), Color.FromArgb(40, 167, 69));
        SetupButton(btnEdit, "Редактировать", new Point(128, 10), Color.FromArgb(0, 123, 255));
        SetupButton(btnDelete, "Удалить", new Point(248, 10), Color.FromArgb(220, 53, 69));
        SetupButton(btnRefresh, "Обновить", new Point(368, 10), Color.FromArgb(108, 117, 125));

        lblStatus.Location = new Point(495, 15);
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.Gray;

        pnlButtons.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh, lblStatus });

        this.Controls.Add(dgvAuthors);
        this.Controls.Add(pnlButtons);
    }

    private static void SetupButton(Button btn, string text, Point location, Color color) {
        btn.Text = text;
        btn.Location = location;
        btn.Size = new Size(115, 30);
        btn.BackColor = color;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
    }
}
