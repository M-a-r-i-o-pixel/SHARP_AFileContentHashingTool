using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Security.Cryptography;

namespace SHARP_AFileContentHashingTool
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
           
            InitializeComponent();
        }

        private void InputSelectButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                InputFilePath.Text = dialog.FileName;
            }
        }

        private void OutputSelectButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                OutputFilePath.Text = dialog.FileName;
            }
        }

        private void HashButton_Click(object sender, RoutedEventArgs e)
        {
            try {
                SimpleHash.HashFile(InputFilePath.Text,OutputFilePath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("\t\t\t!!!Error!!!\n\n " + ex.Message);
            }
        }

        private void Alg0_Checked(object sender, RoutedEventArgs e)
        {
            // this is md5 (the default hashing algorithm used in the hashing function from SimpleHash.cs class)
            SimpleHash.alg = MD5.Create();
            
        }

        private void Alg1_Checked(object sender, RoutedEventArgs e)
        {
            SimpleHash.alg = SHA256.Create();
            
        }

        private void Alg2_Checked(object sender, RoutedEventArgs e)
        {
            SimpleHash.alg = SHA384.Create();
            
        }

        private void Alg3_Checked(object sender, RoutedEventArgs e)
        {
            SimpleHash.alg= RIPEMD160.Create();
            
        }

        private void Alg4_Checked(object sender, RoutedEventArgs e)
        {
            SimpleHash.alg= SHA1.Create();
            
        }

        private void Alg5_Checked(object sender, RoutedEventArgs e)
        {
            SimpleHash.alg= SHA512.Create();
            
        }
    }
}