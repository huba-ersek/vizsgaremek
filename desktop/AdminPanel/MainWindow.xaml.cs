using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO;
using System.Reflection;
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
            foreach (var type in ctx.Model.GetEntityTypes())
            {
                var displayName = type.ClrType.GetCustomAttribute<DisplayAttribute>()?.DisplayName;
                if (displayName == null)
                    continue;
                var tableName = type.GetTableName();
                var menuItem = new MenuItem
                {
                    Header = displayName,
                    Tag = tableName,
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

        private void FillTable(string? tableName)
        {
            using var ctx = new FitnessContext();
            var set = ctx.GetSetByTableName(tableName) ?? throw new InvalidDataException("unknown table name");
            var items = set.ToArray();
            MainTable.ItemsSource = items;
        }

        private void TableItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem menuItem)
                return;
            HelpLabel.Visibility = Visibility.Hidden;
            MainTable.Visibility = Visibility.Visible;
            if (selectedItem != null)
                selectedItem.IsChecked = false;
            selectedItem = menuItem;
            menuItem.IsChecked = true;
            FillTable(menuItem.Tag.ToString());
        }

        private void ExitMenu_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private static DataGridTemplateColumn CreateListBoxColumn(string header, string binding)
        {
            var listBoxFactory = new FrameworkElementFactory(typeof(ListBox));
            listBoxFactory.SetBinding(ItemsControl.ItemsSourceProperty, new Binding(binding));
            return new DataGridTemplateColumn()
            {
                Header = header,
                CellTemplate = new DataTemplate()
                {
                    VisualTree = listBoxFactory
                }
            };
        }

        private void MainTable_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyType.IsPrimitive || e.PropertyType == typeof(string))
                return;
            if (!typeof(IEnumerable<object>).IsAssignableFrom(e.PropertyType))
                return;
            var header = e.Column.Header.ToString()!;
            e.Column = CreateListBoxColumn(header, header);
        }
    }
}