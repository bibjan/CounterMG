using counter.Views;

namespace counter
{
    public partial class AppShell : Shell
    {

        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.CounterPage), typeof(CounterPage));
        }
    }
}
