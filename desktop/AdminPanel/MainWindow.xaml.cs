using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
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

namespace AdminPanel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MenuItem? selectedItem = null;
        public MainWindow()
        {
            InitializeComponent();
        }

        private static void CheckDatabase(DbContext ctx)
        {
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
        }

        private void FillTablesMenu(DbContext ctx)
        {
            foreach (var name in ctx.Model.GetEntityTypes()
                .Select(t => t.GetTableName()))
            {
                var menuItem = new MenuItem
                {
                    Header = name,
                    Tag = name,
                };
                menuItem.Click += TableItem_Click;
                TablesMenu.Items.Add(menuItem);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            using var ctx = new FitnessContext();
            CheckDatabase(ctx);
            FillTablesMenu(ctx);
        }

        private void ResetTable()
        {
            MainTable.Children.Clear();
            MainTable.ColumnDefinitions.Clear();
            MainTable.RowDefinitions.Clear();
        }

        private void SetHeaderRow()
        {
            MainTable.RowDefinitions.Add(new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Auto),
            });
        }

        private void SetColumns(string[] names)
        {
            foreach (var (idx, name) in names.Index())
            {
                MainTable.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(1, GridUnitType.Star),
                });
                var label = new Label
                {
                    Content = name,
                    FontWeight = FontWeights.Bold,
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(1),
                };
                MainTable.Children.Add(label);
                Grid.SetRow(label, 0);
                Grid.SetColumn(label, idx);
            }
        }

        private void FillTable(string? tableName)
        {
            ResetTable();
            using var ctx = new FitnessContext();
            var set = ctx.GetSetByTableName(tableName) ?? throw new InvalidDataException("unknown table name");
            var propNames = set.GetType().GetGenericArguments()[0].GetProperties().Select(i => i.Name).ToArray();
            SetHeaderRow();
            SetColumns(propNames);
        }

        private void TableItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem menuItem)
                return;
            if (selectedItem != null)
                selectedItem.IsChecked = false;
            selectedItem = menuItem;
            menuItem.IsChecked = true;
            FillTable(menuItem.Tag.ToString());
        }
    }
}