
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CourierService
{
    public class Order
    {
        public int Id { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public DateTime Date { get; set; }
    }

    public static class OrderStore
    {
        public static List<Order> Orders = new List<Order>();
    }

    public class OrdersForm : Form
    {
        public OrdersForm()
        {
            Text = "Список заказов";
            Size = new Size(850, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label title = new Label();
            title.Text = "Список заказов";
            title.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(43, 110, 190);
            title.Location = new Point(25, 20);
            title.AutoSize = true;
            Controls.Add(title);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(25, 85);
            grid.Size = new Size(780, 330);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.RowHeadersVisible = false;

            grid.Columns.Add("Id", "№");
            grid.Columns.Add("Sender", "Отправитель");
            grid.Columns.Add("Receiver", "Получатель");
            grid.Columns.Add("Address", "Адрес");
            grid.Columns.Add("Phone", "Телефон");

            foreach (Order order in OrderStore.Orders)
            {
                grid.Rows.Add(
                    order.Id,
                    order.Sender,
                    order.Receiver,
                    order.Address,
                    order.Phone);
            }

            Controls.Add(grid);
        }
    }
}
