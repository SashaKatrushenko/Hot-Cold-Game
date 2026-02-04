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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        public int cislo;
        public Random r;
        public bool koniecHry;
        public int pocetPokusov;
        public const int MaxPocetPokusov = 10;
        public int PoslednaVzdialenost;
        public MainWindow()
        {
           
            InitializeComponent();
            r = new Random();
            cislo = r.Next(1, 101);
            Cheat.Text = cislo.ToString();
            koniecHry = false;
            pocetPokusov = 0;
        }

        private void Button_Click_Skus(object sender, RoutedEventArgs e)
        {
            if (koniecHry) return;
            int zadanieCislo = int.Parse(Zadanie.Text);
            pocetPokusov++;
            Cheat.Text = "Pokusy: 0" + pocetPokusov;
            int aktualnaVzdialenost = Math.Abs(cislo - zadanieCislo);
            if (zadanieCislo == cislo)
            {
                koniecHry = true;
                Info.Text = "Uhadol si!";
                return;
            }
            if (pocetPokusov == MaxPocetPokusov)
            {
                koniecHry = true;
                Info.Text = "Koniec hry. Cislo bolo: " + cislo;
                return;
            }
            if (pocetPokusov == 1)
            {
                if (zadanieCislo < cislo)
                {
                    Info.Text = "Vacsie";
                }
                else
                {
                    Info.Text = "Mensie";
                    
                }
                PoslednaVzdialenost = aktualnaVzdialenost;
                return;
            }
            if (aktualnaVzdialenost < PoslednaVzdialenost)
            {
                Info.Text = "Teplejsie!";
            }
            else if (aktualnaVzdialenost > PoslednaVzdialenost)
            {
                Info.Text = "Chladnejsie!";
            }
            else
            {
                Info.Text = "Rovnaka vzdialenost";
            }
            PoslednaVzdialenost = aktualnaVzdialenost;
        }

        private void Zadanie_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            cislo = r.Next(0, 101);
            Cheat.Text = cislo.ToString();
            koniecHry = false;

        }
    }
}