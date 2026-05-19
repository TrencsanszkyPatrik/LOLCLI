using LolCLI_V2;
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

namespace LolWPF_V2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static List<Hos> hosok = new List<Hos>();
        public MainWindow()
        {
            InitializeComponent();
            Betolt();
            adatok.ItemsSource = hosok;
        }

        private static void Betolt()
        {

            var sorok = File.ReadAllLines("champions2017_V2.txt").Skip(1);
            foreach (var line in sorok)
            {
                hosok.Add(new Hos(line));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            List<Hos> seged = new List<Hos>();
            string keres = input.Text.Trim();
            foreach (var item in hosok)
            {
                if (item.Name.ToLower().Contains(keres.ToLower()))
                    seged.Add(item);
            }
            if(seged.Count > 0)
            {
                adatok.ItemsSource = null;
                adatok.ItemsSource = seged;
            }

            input.Text = "";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                List<Hos> seged = (List<Hos>)adatok.ItemsSource;

                string mentes = "";
                foreach (var item in seged)
                {
                    mentes += $"Név: {item.Name},\tHP: {item.HP}\n";
                }
                string menteshelye = "";

                if (input.Text.Trim().Length > 0)
                    menteshelye += input.Text.Trim() + ".txt";
                else menteshelye += "teljes.txt";

                File.AppendAllText(menteshelye, mentes);
                MessageBox.Show("Sikeres mentés");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }
    }
}