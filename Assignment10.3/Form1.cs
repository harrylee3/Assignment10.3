

using System;
using System.Reflection;
using System.Windows.Forms;

namespace Assignment10._3
{
    public partial class Form1 : Form
    {
        Car newCar;
        List<Car> carList = new List<Car>();

        public Form1()
        {
            InitializeComponent();
            carListDataGridView.DataSource = carList;

        }

        private void createCarButton_Click(object sender, EventArgs e)
        {
            newCar = new Car()
            {
                VIN = vinTextBox.Text,
                Make = makeTextBox.Text,
                Model = modelTextBox.Text,
                Year = int.Parse(yearTextBox.Text),
                Price = double.Parse(priceTextBox.Text)
            };

            carList.Add(newCar);
            vinTextBox.Clear();
            makeTextBox.Clear();
            modelTextBox.Clear();
            yearTextBox.Clear();
            priceTextBox.Clear();

            carListDataGridView.DataSource = null;
            carListDataGridView.DataSource = carList;
            MessageBox.Show("Car object created and added to list!");
        }

        private void editCarButton_Click(object sender, EventArgs e)
        {
            if (carListDataGridView.SelectedRows.Count > 0)
            {
                // Get the selected item from the underlying list
                var selectedEntry = (Car)carListDataGridView.SelectedRows[0].DataBoundItem;
                
                vinTextBox.Text = selectedEntry.VIN;
                makeTextBox.Text = selectedEntry.Make;
                modelTextBox.Text = selectedEntry.Model;
                yearTextBox.Text = selectedEntry.Year.ToString();
                priceTextBox.Text = selectedEntry.Price.ToString();
            }
            else
            {
                // Display error message to select a row
                MessageBox.Show("Please select a row to edit.");
                return;
            }
        }

        private void updateCarButton_Click(object sender, EventArgs e)
        {
            var selectedEntry = (Car)carListDataGridView.SelectedRows[0].DataBoundItem;

            carList.Find(Car => Car.VIN == selectedEntry.VIN).VIN = vinTextBox.Text;
            carList.Find(Car => Car.VIN == selectedEntry.VIN).Make = makeTextBox.Text;
            carList.Find(Car => Car.VIN == selectedEntry.VIN).Model = modelTextBox.Text;
            carList.Find(Car => Car.VIN == selectedEntry.VIN).Year = int.Parse(yearTextBox.Text);
            carList.Find(Car => Car.VIN == selectedEntry.VIN).Price = double.Parse(priceTextBox.Text);
            
            vinTextBox.Clear();
            makeTextBox.Clear();
            modelTextBox.Clear();
            yearTextBox.Clear();
            priceTextBox.Clear();

            carListDataGridView.DataSource = null;
            carListDataGridView.DataSource = carList;
        }

        private void deleteCarButton_Click(object sender, EventArgs e)
        {
            if (carListDataGridView.SelectedRows.Count > 0)
            {
                // Get the selected item from the underlying list
                var selectedEntry = (Car)carListDataGridView.SelectedRows[0].DataBoundItem;

                // Remove the item from the List
                carList.Remove(selectedEntry);
                carListDataGridView.DataSource = null;
                carListDataGridView.DataSource = carList;
            }
            else
            {
                // Display error message to select a row
                MessageBox.Show("Please select a row to delete.");
                return;
            }
        }
    }
}
