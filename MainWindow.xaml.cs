using System;
using System.Collections.Generic;
using System.Linq;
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
using System.IO;
using System.Text.Json;

namespace konyvekasztalk
{
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            try
            {
                string konyvstring = File.ReadAllText("konyvek.json");
                konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvstring);
                KonyvDataGrid.ItemsSource = konyvek;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a fájl olvasása során: {ex.Message}");
            }
        }

        private void Kiir()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize(konyvek, options);
            File.WriteAllText("konyvek.json", fajlba);
        }

        private void hozzaadButton_Click(object sender, RoutedEventArgs e)
        {
            Kiado kiado = new Kiado(
            kiadoTextBox.Text,
            int.Parse(kiadasEvTextBox.Text),
            orszagTextBox.Text
            );

            List<string> szerzok = szerzokTextBox.Text.Split(',').ToList();

            List<string> kategoriak = kategoriakTextBox.Text.Split(',').ToList();

            Konyv ujKonyv = new Konyv(
            cimTextBox.Text,
            szerzok,
            kiado,
            int.Parse(oldalszamTextBox.Text),
            kategoriak,
            int.Parse(arTextBox.Text),
            elkeszultCheckBox.IsChecked == true
            );

            konyvek.Add(ujKonyv);
            KonyvDataGrid.Items.Refresh();
            Kiir();
        }

        private void torolButton_Click(object sender, RoutedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv selectedKonyv)
            {
                konyvek.Remove(selectedKonyv);
                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
            else
            {
                MessageBox.Show("Kérlek, válassz ki egy könyvet a törléshez!");
            }
        }
        private void modositButton_Click(object sender, RoutedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv selectedKonyv)
            {
                Kiado kiado = new Kiado(
                kiadoTextBox.Text,
                int.Parse(kiadasEvTextBox.Text),
                orszagTextBox.Text
                );

                selectedKonyv.cim = cimTextBox.Text;

                selectedKonyv.szerzok = szerzokTextBox.Text.Split(',').ToList();

                selectedKonyv.kiado = kiado;

                selectedKonyv.oldalszam = int.Parse(oldalszamTextBox.Text);

                selectedKonyv.kategoriak = kategoriakTextBox.Text.Split(',').ToList();

                selectedKonyv.ar = int.Parse(arTextBox.Text);

                selectedKonyv.elkeszult = elkeszultCheckBox.IsChecked == true;

                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
            else
            {
                MessageBox.Show("Kérlek, válassz ki egy könyvet a módosításhoz!");
            }
        }
        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv selectedKonyv)
            {
                var k = KonyvDataGrid.SelectedItem as Konyv;

                cimTextBox.Text = k.cim;
                szerzokTextBox.Text = string.Join(", ", k.szerzok);
                kiadoTextBox.Text = k.kiado.nev;
                kiadasEvTextBox.Text = k.kiado.kiadas_ev.ToString();
                orszagTextBox.Text = k.kiado.orszag;
                oldalszamTextBox.Text = k.oldalszam.ToString();
                kategoriakTextBox.Text = string.Join(", ", k.kategoriak);
                arTextBox.Text = k.ar.ToString();
                elkeszultCheckBox.IsChecked = k.elkeszult;
            }
        }



    }
}