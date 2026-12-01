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

namespace KonyvtariBeiratkozas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Olvaso> olvasok = new List<Olvaso>();
        public MainWindow()
        {
            InitializeComponent();

            feltolt(olvasok);
        }

        private void btn_rendeles_Click(object sender, RoutedEventArgs e)
        {
            string felhasznaloNev = (tbFNev.Text != null) ? tbFNev.Text : "Nincs megadva";

            int kor = (tbKor.Text != null) ? int.Parse(tbKor.Text) : 0;

            string kedvMufaj = "Nincs kiválasztva";
            if(cboxMufaj.SelectedItem != null)
            {
                kedvMufaj = cboxMufaj.SelectedItem.ToString()!;
            }

            bool feliratkoz = (cbSub.IsChecked == true) ? true : false;

            string tipus = "Nincs kiválasztva";
            if (rbNyugdijas.IsChecked == true)
            {
                tipus = "Nyugdíjas";
            }
            else if(rbDiak.IsChecked == true)
            {
                tipus = "Diák";
            }
            else
            {
                tipus = "Normál";
            }

            Olvaso olvaso = new Olvaso(felhasznaloNev, kor, kedvMufaj, feliratkoz, tipus);

            StreamWriter sw = new StreamWriter("olvasok.txt",true, Encoding.UTF8);
            sw.WriteLine(olvaso.ToString());
            sw.Close();

            tbEredmeny.Text = "Sikeres regisztráció!";

            feltolt(olvasok);

            UrlapTorlese();
        }

        private void UrlapTorlese()
        {
            tbFNev.Clear();
            tbKor.Clear();
            cboxMufaj.SelectedIndex = -1;
            cbSub.IsChecked = false;
            rbNormal.IsChecked = true;
            tbFNev.Focus();
        }

        private void feltolt(List<Olvaso> olvasok)
        {
            foreach (var item in File.ReadAllLines("olvasok.txt", Encoding.UTF8))
            {
                string[] adatok = item.Split(',');
                olvasok.Add(new Olvaso(adatok[0], int.Parse(adatok[1]), adatok[2], (adatok[3] == "Nem") ? false : true, adatok[4]));
            }
            lbOlvasok.ItemsSource = olvasok;
        }
    }
}