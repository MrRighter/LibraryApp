namespace LibraryApp.Forms;

partial class MainForm {
    private System.ComponentModel.IContainer components = null;

    // Элементы управления 
    private DataGridView dgvBooks;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnClear;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;
    private Button btnExport;
    private Button btnAuthors;
    private Label lblStatus;
    private Panel pnlSearch;
    private Panel pnlButtons;

    protected override void Dispose(bool disposing) {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent() {
        // Создание элементов 
        dgvBooks = new DataGridView();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnClear = new Button();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        btnExport = new Button();
        lblStatus = new Label();
        pnlSearch = new Panel();
        pnlButtons = new Panel();

        // ─── Форма ───────────────────────────────────────────
        this.Text = "Библиотека — управление книгами";
        this.Size = new Size(900, 600);
        this.MinimumSize = new Size(800, 500);
        this.StartPosition = FormStartPosition.CenterScreen;

        // ─── Панель поиска ────────────────────────────────────
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Height = 45;
        pnlSearch.Padding = new Padding(8, 8, 8, 0);

        txtSearch.Location = new Point(8, 10);
        txtSearch.Size = new Size(320, 24);
        txtSearch.PlaceholderText = "Введите название или автора...";
        txtSearch.Font = new Font("Segoe UI", 10);

        btnSearch.Text = "Найти";
        btnSearch.Location = new Point(340, 8);
        btnSearch.Size = new Size(90, 28);

        btnClear.Text = "Сбросить";
        btnClear.Location = new Point(438, 8);
        btnClear.Size = new Size(90, 28);
        pnlSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnClear });

        // ─── DataGridView ─────────────────────────────────────
        dgvBooks.Dock = DockStyle.Fill;
        dgvBooks.ReadOnly = true;
        dgvBooks.AllowUserToAddRows = false;
        dgvBooks.AllowUserToDeleteRows = false;
        dgvBooks.MultiSelect = false;
        dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBooks.RowHeadersVisible = false;
        dgvBooks.BackgroundColor = Color.White;
        dgvBooks.Font = new Font("Segoe UI", 9.5f);
        dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

        // ─── Панель кнопок ────────────────────────────────────
        pnlButtons.Dock = DockStyle.Bottom;
        pnlButtons.Height = 50;
        pnlButtons.Padding = new Padding(8, 8, 8, 8);

        SetupButton(btnAdd, "Добавить", new Point(8, 10), Color.FromArgb(40, 167, 69));
        SetupButton(btnEdit, "Редактировать", new Point(130, 10), Color.FromArgb(0, 123, 255));
        SetupButton(btnDelete, "Удалить", new Point(280, 10), Color.FromArgb(220, 53, 69));
        SetupButton(btnRefresh, "Обновить", new Point(400, 10), Color.FromArgb(108, 117, 125));
        SetupButton(btnExport, "Экспорт CSV", new Point(520, 10), Color.FromArgb(255, 153, 0));

        lblStatus.Text = "Готово";
        lblStatus.Location = new Point(650, 15);
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.Gray;

        pnlButtons.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh, btnExport, lblStatus });
 
        // ─── Добавить на форму ────────────────────────────────
        this.Controls.Add(dgvBooks);
        this.Controls.Add(pnlSearch);
        this.Controls.Add(pnlButtons);
    }

    // Вспомогательный метод для настройки кнопок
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
