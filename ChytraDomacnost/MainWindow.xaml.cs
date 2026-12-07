using ChytraDomacnost.Tridy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChytraDomacnost
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public enum Barvy
        {
            Bila,
            Cervena,
            Modra,
            Zelena
        }

        public List<IZarizeni> zarizeni;
        public MainWindow()
        {
            InitializeComponent();
            zarizeni.Add(new Osvetleni());
            zarizeni.Add(new Televize());
            zarizeni.Add(new Klimatizace());
            zarizeni.Add(new Zaluzie());
            UpdateUI();
        }

        
        string ZjistiStav(IZarizeni z)
        {
            return z.Aktivovano ? "Aktivní" : "Neaktivní";
        }
        void UpdateUI()
        {
            foreach (var z in zarizeni)
            {
                txtStavKlimatizace.Text = ZjistiStav(z);
            }
        }

        void Aktivuj(IZarizeni z)
        {
            z.Aktivovat();
        }
        void Deaktivuj(IZarizeni z)
        {
            z.Deaktivovat();
        }

        void ZpracujAktivaci(Type t,bool naco,bool vsechno)
        {
            foreach(var z in zarizeni)
            {
                if (z.GetType() == t || vsechno)
                {
                    if (naco)
                    {
                        z.Aktivovat();
                    }
                    else
                    {
                        z.Deaktivovat();
                    }
                }
            }
        }

        private void btnZapnoutOsvetleni_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Osvetleni),true,false);
        }

        private void btnVypnoutOsvetleni_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Osvetleni), false, false);
        }

        private void btnZapnoutTelevizi_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Televize), true, false);
        }

        private void btnVypnoutTelevizi_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Televize), false, false);
        }

        private void btnZapnoutKlimatizaci_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Klimatizace), true, false);
        }

        private void btnVypnoutKlimatizaci_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Klimatizace), false, false);
        }

        private void btnZapnoutZaluzie_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Zaluzie), true, false);
        }

        private void btnVypnoutZaluzie_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Zaluzie), false, false);
        }

        private void btnAktivovatVse_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Zaluzie), true, true);
        }

        private void btnDeaktivovatVse_Click(object sender, RoutedEventArgs e)
        {
            ZpracujAktivaci(typeof(Zaluzie), true, false);
        }

        private void btnZobrazitStavy_Click(object sender, RoutedEventArgs e)
        {
            UpdateUI();
        }
    }
}