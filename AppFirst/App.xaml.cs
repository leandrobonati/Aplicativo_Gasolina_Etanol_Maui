namespace AppFirst
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window w = new Window(new AppShell());
            w.Width = 400;
            w.Height = 850; 
            return w;
        }
    }
}