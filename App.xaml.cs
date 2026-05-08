using PandaNote.Data;

namespace PandaNote
{

    public partial class App : Application
    {
        static NotesDatabase database;

        public static NotesDatabase Database
        {
            get
            {
                if (database == null)
                {
                    string dbPath = Path.Combine(FileSystem.AppDataDirectory, "PandaNote.db3");
                    database = NotesDatabase.Instance;

                }
                return database;
            }
        }

        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}
