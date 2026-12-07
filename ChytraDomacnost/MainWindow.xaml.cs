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
    }
}