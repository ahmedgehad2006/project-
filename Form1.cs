using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace project_2
{
    public partial class Form1 : Form
    {

        Car[] cars = new Car[100];
        int carCount = 0;
        Service[] services = new Service[100];
        int serviceCount = 0;

        public Form1()
        {
            InitializeComponent();
        }
        void LoadCars()
        {
            if (File.Exists("cars.txt"))
            {
                StreamReader sr = new StreamReader("cars.txt");

                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',');

                    cars[carCount++] = new Car(
                        int.Parse(data[0]),
                        data[1],
                        data[2],
                        int.Parse(data[3])
                    );
                }

                sr.Close();
            }
        }

        void SaveCars()
        {
            StreamWriter sw = new StreamWriter("cars.txt");

            for (int i = 0; i < carCount; i++)
            {
                sw.WriteLine(cars[i].ToString());
            }

            sw.Close();
        }
        void LoadServices()
        {
            if (File.Exists("services.txt"))
            {
                StreamReader sr = new StreamReader("services.txt");

                string line;

                serviceCount = 0;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',');

                    if (data.Length == 4 && serviceCount < services.Length)
                    {
                        services[serviceCount++] = new Service(
                            int.Parse(data[0]),
                            (ServiceType)Enum.Parse(typeof(ServiceType), data[1]),
                            DateTime.Parse(data[2]),
                            data[3]
                        );
                    }
                }

                sr.Close();
            }
        }
        void SaveServices()
        {
            StreamWriter sw = new StreamWriter("services.txt");

            for (int i = 0; i < serviceCount; i++)
            {
                sw.WriteLine(
                    services[i].CarId + "," +
                    services[i].Type + "," +
                    services[i].ServiceDate + "," +
                    services[i].Notes
                );
            }

            sw.Close();
        }
        void ShowServices()
        {
            dgvServices.Rows.Clear();

            for (int i = 0; i < serviceCount; i++)
            {
                dgvServices.Rows.Add(
                    services[i].CarId,
                    services[i].Type,
                    services[i].ServiceDate.ToShortDateString(),
                    services[i].Notes
                );
            }
        }

        void ShowCars()
        {
            dgvCars.Rows.Clear();

            for (int i = 0; i < carCount; i++)
            {
                dgvCars.Rows.Add(
                    cars[i].Id,
                    cars[i].OwnerName,
                    cars[i].Model,
                    cars[i].Year
                );
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int id;
            int year;

            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("ID غير صحيح");
                return;
            }

            if (!int.TryParse(txtYear.Text, out year))
            {
                MessageBox.Show("Year غير صحيح");
                return;
            }

            cars[carCount++] = new Car(
                id,
                txtOwner.Text,
                txtModel.Text,
                year
            );

            ShowCars();

            MessageBox.Show("Car Added Successfully");
        }
        public void DeleteCar(int id)
        {
            for (int i = 0; i < carCount; i++)
            {
                if (cars[i].Id == id)
                {
                    
                    for (int j = i; j < carCount - 1; j++)
                    {
                        cars[j] = cars[j + 1];
                    }

                    cars[carCount - 1] = null;
                    carCount--;

                    MessageBox.Show("تم حذف العربية");
                    return;
                }
            }

            MessageBox.Show("العربية مش موجودة");

        }
        void RefreshGrid()
        {
            dgvCars.Rows.Clear();

            for (int i = 0; i < carCount; i++)
            {
                dgvCars.Rows.Add(
                    cars[i].Id,
            cars[i].OwnerName,
            cars[i].Model,
            cars[i].Year
                );
            }
        }
        public void DeleteService(int carId)
        {
            for (int i = 0; i < serviceCount; i++)
            {
                if (services[i].CarId == carId)
                {
                    
                    for (int j = i; j < serviceCount - 1; j++)
                    {
                        services[j] = services[j + 1];
                    }

                    services[serviceCount - 1] = null;
                    serviceCount--;

                    MessageBox.Show("تم حذف السيرفيس");
                    return;
                }
            }

            MessageBox.Show("السيرفيس مش موجود");
        }
        void RefreshServiceGrid()
        {
            dgvServices.Rows.Clear();

            for (int i = 0; i < serviceCount; i++)
            {
                dgvServices.Rows.Add(
                    services[i].CarId,
                    services[i].Type,
                    services[i].ServiceDate,
                    services[i].Notes
                );
            }
        }
        void CheckReminders()
        {
            DateTime today = DateTime.Now;

            for (int i = 0; i < serviceCount; i++)
            {
                TimeSpan diff = services[i].ServiceDate - today;

                if (diff.TotalDays <= 3 && diff.TotalDays >= 0)
                {
                    MessageBox.Show(
                        "Reminder: Car ID " + services[i].CarId +
                        " has " + services[i].Type +
                        " service soon on " +
                        services[i].ServiceDate.ToShortDateString()
                    );
                }
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {

            dgvServices.Columns.Clear();
            dgvServices.Columns.Add("CarId", "Car ID");
            dgvServices.Columns.Add("Type", "Type");
            dgvServices.Columns.Add("Date", "Date");
            dgvServices.Columns.Add("Notes", "Notes");

            dgvCars.Columns.Clear();
            dgvCars.Columns.Add("Id", "ID");
            dgvCars.Columns.Add("Owner", "Owner");
            dgvCars.Columns.Add("Model", "Model");
            dgvCars.Columns.Add("Year", "Year");

            cmbType.Items.Add(ServiceType.OilChange);
            cmbType.Items.Add(ServiceType.EngineInspection);
            cmbType.Items.Add(ServiceType.TireCheck);
            cmbType.SelectedIndex = 0;

            LoadCars();
            LoadServices();

            ShowCars();
            ShowServices();

            CheckReminders(); 
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("ID غير صحيح");
                return;
            }

            DateTime date = dtpDate.Value;  

            services[serviceCount++] = new Service(
                id,
                (ServiceType)cmbType.SelectedItem,
                date,
                txtNotes.Text
            );

            ShowServices();

            MessageBox.Show("Service Added");
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            SaveCars();
            MessageBox.Show("Cars Saved");
        }

        private void btnSaveServices_Click(object sender, EventArgs e)
        {
            SaveServices();
            MessageBox.Show("Services Saved");
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;

            if (int.TryParse(txtId.Text, out id))
            {
                DeleteCar(id);
                RefreshGrid(); 
            }
            else
            {
                MessageBox.Show("ادخل ID صح");
            }
        }

        private void btnDeleteService_Click(object sender, EventArgs e)
        {
            int id;

            if (int.TryParse(txtId.Text, out id))
            {
                DeleteService(id);
                RefreshServiceGrid();
            }
            else
            {
                MessageBox.Show("ادخل رقم صح");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
        
    }
