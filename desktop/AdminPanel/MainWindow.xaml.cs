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
                var tableName = type.GetTableName();
                var menuItem = new MenuItem
                {
                    Header = displayName ?? tableName,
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

        private void ResetTable()
        {
            MainTable.Children.Clear();
            MainTable.ColumnDefinitions.Clear();
            MainTable.RowDefinitions.Clear();
        }

        private static ListBox MakeListBoxFrom(IEnumerable<string> values)
        {
            var list = new ListBox();
            foreach (string value in values)
            {
                list.Items.Add(value);
            }
            return list;
        }

        private void SetHeaderRow()
        {
            MainTable.RowDefinitions.Add(new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Auto),
            });
        }

        private void SetIntoTable(UIElement element, int row, int col)
        {
            MainTable.Children.Add(element);
            Grid.SetRow(element, row);
            Grid.SetColumn(element, col);
        }

        private void SetRow(int row, object item, PropertyInfo[] props)
        {
            foreach (var (col, prop) in props.Index())
            {
                object? value = prop.GetValue(item);
                object content;
                if (value is IEnumerable<object> values && value is not string)
                {
                    content = MakeListBoxFrom(values.Select(item => item.ToString()!));
                }
                else
                {
                    content = value?.ToString() ?? string.Empty;
                }
                var label = new Label
                {
                    Content = content,
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                };
                SetIntoTable(label, row, col);
            }
        }

        private void SetRows(IEnumerable<object> items, PropertyInfo[] props)
        {
            foreach (var (row, item) in items.Index())
            {
                MainTable.RowDefinitions.Add(new RowDefinition
                {
                    Height = new GridLength(1, GridUnitType.Auto),
                });
                SetRow(row + 1, item, props);
            }
        }

        private void SetColumns(IEnumerable<string> names)
        {
            foreach (var (idx, name) in names.Index())
            {
                MainTable.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(1, GridUnitType.Auto),
                });
                var label = new Label
                {
                    Content = name,
                    FontWeight = FontWeights.Bold,
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                };
                SetIntoTable(label, 0, idx);
            }
        }

        private void FillTable(string? tableName)
        {
            ResetTable();
            using var ctx = new FitnessContext();
            var set = ctx.GetSetByTableName(tableName) ?? throw new InvalidDataException("unknown table name");
            var items = set.ToArray();
            var props = set.GetType().GetGenericArguments()[0].GetProperties();
            SetHeaderRow();
            SetColumns(props.Select(i => i.Name));
            SetRows(items, props);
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

        private void ExitMenu_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}