using System.Windows;
using SurvivalArena.Services;

namespace SurvivalArena
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Uygulama başlangıcında ses dosyalarını oluştur
            SoundGenerator.GenerateAllSounds();
        }
    }
}
