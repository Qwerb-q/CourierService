
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CourierService
{
    public class OrderForm : Form
    {
        private TextBox senderBox;
        private TextBox receiverBox;
        private TextBox addressBox;
        private TextBox phoneBox;

        public OrderForm()
        {
            Text = "Оформление заказа";
            Size = new Size(500, 530);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label title = new Label();
            title.Text = "Новый заказ";
            title.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(43, 110, 190);
            title.Location = new Point(35, 25);
            title.AutoSize = true;
            Controls.Add(title);

            senderBox = AddField("Отправитель:", 95);
            receiverBox = AddField("Получатель:", 175);
            addressBox = AddField("Адрес доставки:", 255);
            phoneBox = AddField("Телефон получателя:", 335);

            Button save = new Button();
            save.Text = "Создать заказ";
            save.Location = new Point(35, 420);
            save.Size = new Size(190, 45);
            save.BackColor = Color.FromArgb(43, 110, 190);
            save.ForeColor = Color.White;
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.Click += SaveOrder;
            Controls.Add(save);
        }

        private TextBox AddField(string label, int y)
        {
            Label caption = new Label();
            caption.Text = label;
            caption.Location = new Point(35, y);
            caption.AutoSize = true;
            Controls.Add(caption);

            TextBox box = new TextBox();
            box.Location = new Point(35, y + 25);
            box.Size = new Size(410, 28);
            box.Font = new Font("Segoe UI", 10);
            Controls.Add(box);

            return box;
        }

        private void SaveOrder(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(senderBox.Text) ||
                string.IsNullOrWhiteSpace(receiverBox.Text) ||
                string.IsNullOrWhiteSpace(addressBox.Text) ||
                string.IsNullOrWhiteSpace(phoneBox.Text))
            {
                MessageBox.Show(
                    "Заполните все поля!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Order order = new Order();
            order.Id = OrderStore.Orders.Count + 1;
            order.Sender = senderBox.Text;
            order.Receiver = receiverBox.Text;
            order.Address = addressBox.Text;
            order.Phone = phoneBox.Text;
            order.Date = DateTime.Now;

            OrderStore.Orders.Add(order);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
