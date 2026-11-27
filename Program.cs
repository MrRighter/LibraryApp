using LibraryApp.Forms;

static class Program {
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main() {
        ApplicationConfiguration.Initialize();

        // Включить визуальные стили (скруглённые кнопки, тени)
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.Run(new MainForm());
    }
}
