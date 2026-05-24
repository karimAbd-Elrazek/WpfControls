using System.Collections.Generic;
using System.Windows.Controls;

namespace WpfThemes.Demo.Pages
{
    [Demo("Data", "DataGrid &amp; TreeView", order: 1)]
    public partial class DataGridDemo : UserControl
    {
        private class Row { public int Id { get; set; } public string Name { get; set; } public int Qty { get; set; } public bool IsActive { get; set; } }

        public DataGridDemo()
        {
            InitializeComponent();
            Grid.ItemsSource = new List<Row>
            {
                new Row { Id = 1, Name = "Wrenches", Qty = 12, IsActive = true },
                new Row { Id = 2, Name = "Hammers", Qty = 5, IsActive = true },
                new Row { Id = 3, Name = "Drills", Qty = 0, IsActive = false },
                new Row { Id = 4, Name = "Saws", Qty = 3, IsActive = true },
            };
        }
    }
}
