using System.IO;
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

namespace dolgozataczeladam2025108
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        class Dolgozo
        {
            public string Nev { get; set; }
            public string Beosztas { get; set; }
            public string Email { get; set; }
            public string Telefonszam { get; set; }
            public string Fizetes { get; set; }
            public string Nem { get; set; }
        }
        /// a beolvasásra https://www.geeksforgeeks.org/c-sharp/how-to-read-and-write-a-text-file-in-c-sharp ezen a linken kerestem rá mivel nem voltam itt az elozo par oran+ microsoft learn oldalrol is 
        List<Dolgozo> dolgozok = new List<Dolgozo>();
        string fajl = "dolgozok.txt";

        public MainWindow()
        {
            InitializeComponent();
            Fileplvasas();
            Beosztasokmegj();
            Listatolistbox();
        }
        /// <summary>
        /// ide is az előző linkről kerestem megoldásokat
        /// </summary>
        void Fileplvasas()
        {
            dolgozok.Clear();
            if (!File.Exists(fajl))
                return;
            
            var sorok = File.ReadAllLines(fajl, Encoding.UTF8).ToList();
            if (sorok.Count <= 1) return; 
            foreach (string sor in sorok.Skip(1))
            {
                var mezok = sor.Split(';');
                if (mezok.Length == 6)
                {
                    dolgozok.Add(new Dolgozo
                    {
                        Nev = mezok[0],
                        Beosztas = mezok[1],
                        Email = mezok[2],
                        Telefonszam = mezok[3],
                        Fizetes = mezok[4],
                        Nem = mezok[5]
                    });
                }
            }
        }

        void Beosztasokmegj()
            //őszintén nem tudtam teljesen hogy hogyan kell feltölteni a combo boxot szoval ai segitseget kertem
        {
            
            var tipusok = dolgozok.Select(d => d.Beosztas).Distinct().ToList();
            BeosztasComboBox.Items.Clear();
            foreach (var tipus in tipusok)
                BeosztasComboBox.Items.Add(tipus);

            if (BeosztasComboBox.Items.Count > 0)
                BeosztasComboBox.SelectedIndex = 0;
        }

        void Listatolistbox()
        {
            DolgozokListBox.Items.Clear();
            foreach (var dolgozo in dolgozok)
                DolgozokListBox.Items.Add(dolgozo.Nev);
        }
        
        private void dolgozoklistboxValtozas(object sender, SelectionChangedEventArgs e)
        {
            int index = DolgozokListBox.SelectedIndex;
            if (index < 0) return;
            var d = dolgozok[index];
            NevLabel.Content = "Név: " + d.Nev;
            BeosztasLabel.Content = "Beosztás: " + d.Beosztas;
            EmailLabel.Content = "E-mail: " + d.Email;
            TelefonszamLabel.Content = "Telefonszám: " + d.Telefonszam;
            FizetesLabel.Content = "Fizetés: " + d.Fizetes;
            NemLabel.Content = "Nem: " + d.Nem;
        }
        
        private void FelvitelButton_Click(object sender, RoutedEventArgs e)
        {
            string nev = UjNevBox.Text.Trim();
            string beosztas = BeosztasComboBox.Text;
            string email = UjEmailBox.Text.Trim();
            string telefonszam = UjTelefonszamBox.Text.Trim();
            string fizetes = UjFizetesBox.Text.Trim();
            string nem = FerfiRadio.IsChecked == true ? "Férfi" : "Nő";
            if (nev == "" || beosztas == "" || email == "" || telefonszam == "" || fizetes == "")
            {
                MessageBox.Show("Minden mezőt tölts ki!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var ujDolgozo = new Dolgozo
            {
                Nev = nev,
                Beosztas = beosztas,
                Email = email,
                Telefonszam = telefonszam,
                Fizetes = fizetes,
                Nem = nem
            };
            dolgozok.Add(ujDolgozo);
            //ugye a StreamWriter is a leglső linken volt található
            using (StreamWriter sw = new StreamWriter(fajl, true, Encoding.UTF8))
            {
                sw.WriteLine($"{ujDolgozo.Nev};{ujDolgozo.Beosztas};{ujDolgozo.Email};{ujDolgozo.Telefonszam};{ujDolgozo.Fizetes};{ujDolgozo.Nem}");
            }
            Beosztasokmegj();
            Listatolistbox();
            MessageBox.Show("Sikeres felvitel!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

}
