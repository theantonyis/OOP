using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace Lab10
{
    public partial class Form1 : Form
    {
        private List<Apartment> apartments = new List<Apartment>();
        private string filePath = "apartments.json";
        private bool isDragging = false;
        private int offsetX, offsetY;

        public Form1()
        {
            InitializeComponent();
            LoadApartments();
            UpdateSummary();
            HookMouseDownToAllControls();
        }
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Apartment apt = new Apartment
                {
                    Number = int.Parse(txtNumber.Text),
                    Area = double.Parse(txtArea.Text),
                    Rooms = int.Parse(comboRooms.SelectedItem.ToString()),
                    ElectricityUsage = double.Parse(txtElectricity.Text)
                };

                apartments.Add(apt);
                UpdateListBox();
                SaveApartments();
                UpdateSummary();
                MessageBox.Show($"Квартира додана! Кількість кімнат: {apt.Rooms}");
            }
            catch { MessageBox.Show("Помилка введення даних!"); }
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            int index = listBoxApartments.SelectedIndex;
            if (index >= 0)
            {
                try
                {
                    apartments[index].Number = int.Parse(txtNumber.Text);
                    apartments[index].Area = double.Parse(txtArea.Text);
                    apartments[index].Rooms = int.Parse(comboRooms.SelectedItem.ToString());
                    apartments[index].ElectricityUsage = double.Parse(txtElectricity.Text);

                    UpdateListBox();
                    SaveApartments();
                    UpdateSummary();
                    MessageBox.Show("Зміни збережено!");
                }
                catch { MessageBox.Show("Помилка введення даних!"); }
            }
        }
        
        private void btnAuthor_Click(object sender, EventArgs e)
        {
            FormAuthor authorForm = new FormAuthor();
            authorForm.Show();
        }

        private void UpdateListBox()
        {
            listBoxApartments.Items.Clear();
            foreach (var apt in apartments)
                listBoxApartments.Items.Add(apt);
        }

        private void SaveApartments()
        {
            string json = JsonSerializer.Serialize(apartments, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        private void LoadApartments()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                apartments = JsonSerializer.Deserialize<List<Apartment>>(json) ?? new List<Apartment>();
                UpdateListBox();
            }
        }

        private void listBoxApartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBoxApartments.SelectedIndex;
            if (index >= 0)
            {
                var apt = apartments[index];
                txtNumber.Text = apt.Number.ToString();
                txtArea.Text = apt.Area.ToString();
                comboRooms.SelectedItem = apt.Rooms.ToString();
                txtElectricity.Text = apt.ElectricityUsage.ToString();
            }
        }

        private void UpdateSummary()
        {
            if (apartments.Count == 0)
            {
                lblSummary.Text = "Квартир немає";
                return;
            }

            lblSummary.Text = $"Квартир: {apartments.Count}, " +
                              $"Середня площа: {apartments.Average(a => a.Area):F2} м², " +
                              $"Загальна електроенергія: {apartments.Sum(a => a.ElectricityUsage):F2} кВт·год";
        }
        
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                isDragging = true;
                offsetX = e.X; offsetY = e.Y;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                this.Left = Cursor.Position.X - offsetX;
                this.Top = Cursor.Position.Y - offsetY;
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                isDragging = false;
        }
        
        private void HookMouseDownToAllControls()
        {
            this.MouseDown += Global_MouseDown;
            HookRecursive(this);
        }

        private void HookRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.MouseDown += Global_MouseDown;
                if (c.HasChildren) HookRecursive(c);
            }
        }
        
        private void Global_MouseDown(object? sender, MouseEventArgs e)
        {
            if (sender is Control clicked)
            {
                if (clicked == listBoxApartments) return;
                
                if (clicked is Button) return;
                
                Control[] editing = { txtNumber, txtArea, comboRooms, txtElectricity };
                if (editing.Contains(clicked)) return;
            }

            var ptInList = listBoxApartments.PointToClient(Control.MousePosition);
            if (!listBoxApartments.ClientRectangle.Contains(ptInList))
            {
                if (listBoxApartments.SelectedIndex >= 0)
                {
                    listBoxApartments.ClearSelected();
                    txtNumber.Text = string.Empty;
                    txtArea.Text = string.Empty;
                    comboRooms.SelectedIndex = -1;
                    txtElectricity.Text = string.Empty;
                }
            }
        }
    }
}
