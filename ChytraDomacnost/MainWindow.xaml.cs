using ChytraDomacnost.Tridy;
using System.Diagnostics;
using System.Security.AccessControl;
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

        public List<Zarizeni> zarizeni;
        public MainWindow()
        {
            InitializeComponent();
            zarizeni = new List<Zarizeni>();
            zarizeni.Add(new Osvetleni());
            zarizeni.Add(new Televize("Samsung"));
            zarizeni.Add(new Klimatizace());
            zarizeni.Add(new Zaluzie(150));
            UpdateUI();
        }

        void PridejVypis(string Napis,double cislo)
        {
            lstStavy.Items.Clear();
            Label pavel = new Label();

            pavel.Content = Napis + cislo;

            lstStavy.Items.Add(pavel);
        }
        void ZjistiNerovnost(bool nerovnost, string PripadnaZprava, double cislo)
        {
            if (nerovnost)
            {
                PridejVypis(PripadnaZprava,cislo);
            }
        }
        string ZjistiStav(Zarizeni z)
        {
            return z.Aktivovano ? "Aktivní" : "Neaktivní";
        }
        void UpdateUI()
        {
            if (zarizeni == null) return;
            foreach (var z in zarizeni)
            {
                
                // switch nefungoval, stejně nenávidim switch (v IMP ho bohužel mám)
                if (z is Osvetleni svetlo) // Pomohla mi AI
                {
                    txtStavOsvetleni.Text = ZjistiStav(svetlo);
                    ZjistiNerovnost(sldIntenzita.Value != svetlo.intenzita,"Změněna intenzita: ", sldIntenzita.Value);
                    svetlo.ZmenIntenzitu(sldIntenzita.Value);
                    ZjistiNerovnost((byte)cmbBarva.SelectedIndex != svetlo.barva, "Změněna barva na index: ", (byte)cmbBarva.SelectedIndex);
                    svetlo.ZmenBarvu((byte)cmbBarva.SelectedIndex);
                }
                else if (z is Klimatizace klima)
                {
                    txtStavKlimatizace.Text = ZjistiStav(klima);
                    float cislo;
                    if (!float.TryParse(txtPozadovanaTeplota.Text, out cislo))
                    {
                        MessageBox.Show("špatně");
                        txtPozadovanaTeplota.Text = "0";
                        return;
                    }
                    ZjistiNerovnost(cislo != klima.pozadovanaTeplota, "Změněna požadovaná teplota: ", cislo);
                    klima.ZmenTeplotu(cislo);
                    if (klima.teplota < cislo)
                    {
                        klima.teplota++;
                    }
                    else if (klima.teplota > cislo)
                    {
                        klima.teplota--;
                    }
                    txtAktualniTeplota.Text = "Aktuální teplota: " + klima.teplota +"°C";
                }
                else if (z is Televize telka)
                {
                    //svetlo.ZmenBarvu(1);
                    txtStavTelevize.Text = ZjistiStav(telka);
                }
                else if (z is Zaluzie velkeZaluzie)
                {
                    //svetlo.ZmenBarvu(1);
                    txtStavZaluzie.Text = ZjistiStav(velkeZaluzie);
                }
                //Můj chybný pokus
                /*if (z.GetType() == typeof(Osvetleni))
                {
                    Osvetleni svetlo = (Osvetleni)z;
                    txtStavOsvetleni.Text = ZjistiStav(svetlo);
                    svetlo.ZmenBarvu(1);
                    cmbBarva.SelectedIndex = svetlo.barva;
                }*/
            }
        }

        void Aktivuj(Zarizeni z)
        {
            z.Aktivovat();
        }
        void Deaktivuj(Zarizeni z)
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
            UpdateUI();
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
            ZpracujAktivaci(typeof(Zaluzie), false, true);
        }

        private void btnZobrazitStavy_Click(object sender, RoutedEventArgs e)
        {
            UpdateUI();
        }
        private void cmbBarva_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUI();
        }

        private void sldIntenzita_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateUI();
        }

        private void txtPozadovanaTeplota_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateUI();
        }
    }
}