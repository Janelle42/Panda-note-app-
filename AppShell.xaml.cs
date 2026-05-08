namespace PandaNote
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register a route for NotePage so it can be navigated to using Shell navigation
            Routing.RegisterRoute(nameof(Views.NotePage) , typeof(Views.NotePage));
        }
    }
}
