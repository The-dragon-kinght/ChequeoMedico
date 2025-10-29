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

namespace ChequeoMedico
{
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void btnEvaluarDolor_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtNivelDolor.Text, out int nivelDolor))
            {
                if (nivelDolor >= 1 && nivelDolor <= 3)
                {
                    MessageBox.Show("Dolor leve");
                }
                else if (nivelDolor >= 4 && nivelDolor <= 6)
                {
                    MessageBox.Show("Dolor moderado");
                }
                else if (nivelDolor >= 7 && nivelDolor <= 10)
                {
                    MessageBox.Show("Dolor intenso");
                }
                else
                {
                    MessageBox.Show("Por favor ingresa un número entre 1 y 10.");
                }
            }
            else
            {
                MessageBox.Show("Solo se permiten números.");
            }
    }

        private void btnEvaluarFatiga_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtFatiga.Text, out int nivelFatiga))
            {
                if (nivelFatiga >= 1 && nivelFatiga <= 3)
                {
                    MessageBox.Show("Fatiga leve");
                }
                else if (nivelFatiga >= 4 && nivelFatiga <= 6)
                {
                    MessageBox.Show("Fatiga moderada");
                }
                else if (nivelFatiga >= 7 && nivelFatiga <= 10)
                {
                    MessageBox.Show("Fatiga severa");
                }
                else
                {
                    MessageBox.Show("Por favor ingresa un número entre 1 y 10.");
                }
            }
            else
            {
                MessageBox.Show("Solo se permiten números.");
            }
        }

        private void btnEvaluarTemperatura_Click(object sender, RoutedEventArgs e)
        {

            Random random = new Random();
           
            double Temp = random.NextDouble() * (41.0 - 35.0) + 35.0;

            Temp = Math.Round(Temp, 1);

            string resultado = $"Temperatura medida: {Temp} °C. \nResultado: ";

            if (Temp < 36.0)
            {
                resultado += "Hipotermia";
            }
            else if (Temp <= 37.5)
            {
                resultado += "Normal";
            }
            else
            {
                resultado += "Fiebre";
            }

            MessageBox.Show(resultado, "Resultado de Temperatura");

        }



        private void btnFrecuenciaCardiaca_Click(object sender, RoutedEventArgs e)
        {

            Random random = new Random();

            int FC = random.Next(40, 141);

            string resultado = $"Frecuencia Cardíaca medida: {FC} lpm. \nResultado: ";

            if (FC < 60)
            {
                resultado += "Bradicardia";
            }
            else if (FC <= 100)
            {
                resultado += "Normal";
            }
            else
            {
                resultado += "Taquicardia";
            }

            MessageBox.Show(resultado, "Resultado de Frecuencia Cardíaca");

        }



        private void btnFrecuenciaRespiratoria_Click(object sender, RoutedEventArgs e)
        {

            Random random = new Random();

          
            int FR = random.Next(8, 31);

            string resultado = $"Frecuencia Respiratoria medida: {FR} resp/min. \nResultado: ";

            if (FR < 12)
            {
                resultado += "Respiración lenta";
            }
            else if (FR <= 20)
            {
                resultado += "Respiración normal";
            }
            else
            {
                resultado += "Respiración rápida";
            }

            MessageBox.Show(resultado, "Resultado de Frecuencia Respiratoria");


        }





    }
}