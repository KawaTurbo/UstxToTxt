using System.Configuration;
using System.Data;
using System.Windows;
using UstxToTxt.Services;

namespace UstxToTxt
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public AppSettings Settings { get; } = new AppSettings();

        public App()
        {
            Settings.Load();
        }
        protected override void OnExit(ExitEventArgs e)
        {
            Settings.Save();

            base.OnExit(e);
        }
    }

}
