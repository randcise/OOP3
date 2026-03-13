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

            decimal totalCost = 0;
            int totalRooms = 0;
            string details = "";

            
            if (cb1Bed.Checked)
            {
                int qty = (int)nudQty1.Value;
                if (qty > 0)
                {
                    totalCost += 1000 * qty;
                    totalRooms += qty;
                    details += $"- 1-місткий: {qty} шт.\r\n";
                }
            }

            
            if (cb2Bed.Checked)
            {
                int qty = (int)nudQty2.Value;
                if (qty > 0)
                {
                    totalCost += 1500 * qty;
                    totalRooms += qty;
                    details += $"- 2-місткий: {qty} шт.\r\n";
                }
            }

            
            if (cb3Bed.Checked)
            {
                int qty = (int)nudQty3.Value;
                if (qty > 0)
                {
                    totalCost += 2000 * qty;
                    totalRooms += qty;
                    details += $"- 3-місткий: {qty} шт.\r\n";
                }
            }

            
            if (totalRooms == 0)
            {
                MessageBox.Show("Будь ласка, оберіть хоча б один тип номеру та вкажіть кількість (більше нуля).", "Увага");
                return;
            }

            
            if (totalRooms > 10)
            {
                decimal discount = totalCost * 0.30m; // 30% знижка
                decimal finalCost = totalCost - discount;

                txtResult.Text = $"--- Деталі замовлення ---\r\n" +
                                 details +
                                 $"-------------------------\r\n" +
                                 $"Загальна кількість: {totalRooms} шт.\r\n" +
                                 $"Сума: {totalCost} грн\r\n" +
                                 $"Знижка (30%): -{discount} грн\r\n" +
                                 $"ДО СПЛАТИ: {finalCost} грн";
            }
            else
            {
                txtResult.Text = $"--- Деталі замовлення ---\r\n" +
                                 details +
                                 $"-------------------------\r\n" +
                                 $"Загальна кількість: {totalRooms} шт.\r\n" +
                                 $"ДО СПЛАТИ: {totalCost} грн";
            }
        }
        

        private void btnClear_Click(object sender, EventArgs e)
        {
            cb1Bed.Checked = false;
            cb2Bed.Checked = false;
            cb3Bed.Checked = false;
           
            nudQty1.Value = 0;
            nudQty2.Value = 0;
            nudQty3.Value = 0;
            txtResult.Clear();
        }
    }
}
