using System;
using System.Windows.Forms;

namespace wf324
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double mass = double.Parse(txtMass.Text);
                double height = trackBarHeight.Value;
                double g = 9.81; 

                double potentialEnergy = mass * g * height;

                lblPotentialEnergy.Text = "Потенциальная энергия: " + Math.Round(potentialEnergy, 2) + " Дж";
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректное число для массы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}