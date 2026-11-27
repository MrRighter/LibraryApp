namespace LibraryApp.Forms;

partial class BookForm {
    private Label lblTitle, lblAuthor, lblGenre, lblPrice, lblYear;
    private TextBox txtTitle, txtPrice, txtYear;
    private ComboBox cmbAuthor, cmbGenre;
    private CheckBox chkAvailable;
    private Button btnSave, btnCancel;

    private void InitializeComponent() {
        // Инициализация элементов 
        lblTitle = new Label { Text = "Название:", Location = new Point(15, 20), AutoSize = true };
        lblAuthor = new Label { Text = "Автор:", Location = new Point(15, 60), AutoSize = true };
        lblGenre = new Label { Text = "Жанр:", Location = new Point(15, 100), AutoSize = true };
        lblPrice = new Label { Text = "Цена, руб.:", Location = new Point(15, 140), AutoSize = true };
        lblYear = new Label { Text = "Год изд.:", Location = new Point(15, 180), AutoSize = true };

        txtTitle = new TextBox { Location = new Point(120, 17), Size = new Size(260, 24) };
        cmbAuthor = new ComboBox { Location = new Point(120, 57), Size = new Size(260, 24), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbGenre = new ComboBox { Location = new Point(120, 97), Size = new Size(260, 24), DropDownStyle = ComboBoxStyle.DropDownList };
        txtPrice = new TextBox { Location = new Point(120, 137), Size = new Size(120, 24) };
        txtYear = new TextBox { Location = new Point(120, 177), Size = new Size(80, 24) };

        chkAvailable = new CheckBox { Text = "Книга доступна", Location = new Point(120, 215), Checked = true, AutoSize = true };

        // Кнопка "Сохранить" – настройка по частям (избегаем ошибки CS0103)
        btnSave = new Button();
        btnSave.Text = "Сохранить";
        btnSave.Location = new Point(120, 250);
        btnSave.Size = new Size(120, 32);
        btnSave.BackColor = Color.FromArgb(40, 167, 69);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnSave.Cursor = Cursors.Hand;

        // Кнопка "Отмена" – аналогично
        btnCancel = new Button();
        btnCancel.Text = "Отмена";
        btnCancel.Location = new Point(260, 250);
        btnCancel.Size = new Size(120, 32);
        btnCancel.BackColor = Color.FromArgb(108, 117, 125);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnCancel.Cursor = Cursors.Hand;

        this.Text = "Книга";
        this.Size = new Size(420, 340);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        this.Controls.AddRange(new Control[]
        {
            lblTitle, lblAuthor, lblGenre, lblPrice, lblYear,
            txtTitle, cmbAuthor, cmbGenre, txtPrice, txtYear,
            chkAvailable, btnSave, btnCancel
        });
    }
}
