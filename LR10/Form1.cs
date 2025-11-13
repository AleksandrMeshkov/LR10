using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR10
{
    public partial class Form1 : Form
    {
        private Stack<Apartment> apartmentStack;
        public Form1()
        {
            InitializeComponent();
            apartmentStack = new Stack<Apartment>();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Введите количество комнат для поиска", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int targetRooms = int.Parse(textBox1.Text);
                List<Apartment> foundApartments = new List<Apartment>();

                foreach (var apartment in apartmentStack.ToArray())
                {
                    if (apartment.RoomCount == targetRooms)
                    {
                        foundApartments.Add(apartment);
                    }
                }

                if (foundApartments.Count > 0)
                {
                    string result = $"Найдено квартир с {targetRooms} комнатами: {foundApartments.Count}\n\n";
                    foreach (var apartment in foundApartments)
                    {
                        result += apartment + "\n";
                    }

                    MessageBox.Show(result, "Результаты поиска",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Квартир с {targetRooms} комнатами не найдено", "Результаты поиска",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректное число комнат", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (apartmentStack.Count == 0)
            {
                MessageBox.Show("Коллекция пуста", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Apartment removedApartment = apartmentStack.Pop();
            UpdateListBox();

            MessageBox.Show($"Удалена квартира:\n{removedApartment}", "Удаление завершено",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Введите адрес квартиры", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Apartment newApartment = new Apartment(
                    txtAddress.Text,
                    int.Parse(txtRooms.Text),
                    double.Parse(txtArea.Text),
                    int.Parse(txtFloor.Text),
                    decimal.Parse(txtPrice.Text)
                );

                apartmentStack.Push(newApartment);
                UpdateListBox();
                ClearInputFields();

                MessageBox.Show("Квартира успешно добавлена в коллекцию", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность введенных числовых значений", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisplayAll_Click(object sender, EventArgs e)
        {
            if (apartmentStack.Count == 0)
            {
                MessageBox.Show("Коллекция пуста", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            UpdateListBox();
            MessageBox.Show($"Всего квартир в коллекции: {apartmentStack.Count}", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFloor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtArea_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRooms_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstApartments_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void UpdateListBox()
        {
            lstApartments.Items.Clear();

            foreach (var apartment in apartmentStack)
            {
                lstApartments.Items.Add(apartment.ToString());
            }
        }

        private void ClearInputFields()
        {
            txtAddress.Clear();
            txtRooms.Clear();
            txtArea.Clear();
            txtFloor.Clear();
            txtPrice.Clear();
        }
    }
}
