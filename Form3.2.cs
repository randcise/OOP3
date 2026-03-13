using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnOK;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            txtResult.Clear();

            int roomQty = (int)nudRoomQty.Value;
    
            if (roomQty <= 0)
            {
                MessageBox.Show("Будь ласка, вкажіть кількість номерів (більше нуля).", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal pricePerRoom = 0;
            string roomType = "";

            if (rb1Bed.Checked)
            {
                pricePerRoom = 1000;
                roomType = "1 місткий";
            }
            else if (rb2Bed.Checked)
            {
                pricePerRoom = 1500;
                roomType = "2 місткий";
            }
            else if (rb3Bed.Checked)
            {
                pricePerRoom = 2000;
                roomType = "3 місткий";
            }
            else
            {
                MessageBox.Show("Будь ласка, оберіть тип номеру.", "Увага");
                return;
            }
            decimal totalCost = pricePerRoom * roomQty;

            if (roomQty > 10)
            {
                decimal discount = totalCost * 0.30m;
                totalCost -= discount;

                txtResult.Text = $"--- Деталі замовлення ---\r\n" +
                                 $"Тип номеру: {roomType}\r\n" +
                                 $"Кількість номерів: {roomQty}\r\n" +
                                 $"Знижка (30%): -{discount} грн\r\n" +
                                 $"-------------------------\r\n" +
                                 $"ДО СПЛАТИ: {totalCost} грн";
            }
            else
            {
                txtResult.Text = $"--- Деталі замовлення ---\r\n" +
                                 $"Тип номеру: {roomType}\r\n" +
                                 $"Кількість номерів: {roomQty}\r\n" +
                                 $"-------------------------\r\n" +
                                 $"ДО СПЛАТИ: {totalCost} грн";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rb1Bed.Checked = false;
            rb2Bed.Checked = false;
            rb3Bed.Checked = false;

            nudRoomQty.Value = 0;
            txtResult.Clear();
        }
    }
}
