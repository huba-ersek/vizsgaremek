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
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace AdminPanel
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            using var ctx = new FitnessContext();
            var databaseCreator = ctx.GetService<IRelationalDatabaseCreator>();
            if (!databaseCreator.Exists() || !databaseCreator.HasTables())
            {
                MessageBox.Show(
                    "Az adatbázis még nem létezik, vagy üres! A migrációt az artisan végzi!\n\n" +
                    "Az OK gombra kattintva a program kilép!",
                    "Hiba",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                Environment.Exit(-1);
            }
            foreach (var name in ctx.Model.GetEntityTypes()
                .Select(t => t.GetTableName()))
            {
                var menuItem = new MenuItem
                {
                    Header = name
                };
                TablakMenu.Items.Add(menuItem);//(name, null, TableItem_Click!);
            }
        }
    }
}