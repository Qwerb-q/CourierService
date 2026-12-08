
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CourierService
{
    public class MainForm : Form
    {
        private Color blue = Color.FromArgb(43, 110, 190);
        private Color background = Color.FromArgb(244, 247, 251);

        public MainForm()
        {
            Text = "CourierService — Курьерская служба";
            Size = new Size(1000, 650);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = new Font("Segoe UI", 10);

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 90;
            header.BackColor = Color.White;
            Controls.Add(header);

            Label logo = new Label();
            logo.Text = "COURIER SERVICE";
            logo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            logo.ForeColor = blue;
            logo.Location = new Point(35, 25);
            logo.AutoSize = true;
            header.Controls.Add(logo);

            Label subtitle = new Label();
            subtitle.Text = "Система управления доставкой";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(38, 58);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            Label welcome = new Label();
            welcome.Text = "Добро пожаловать!";
            welcome.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            welcome.ForeColor = Color.FromArgb(35, 48, 65);
            welcome.Location = new Point(55, 145);
            welcome.AutoSize = true;
            Controls.Add(welcome);

            Label description = new Label();
            description.Text = "Управляйте отправлениями и отслеживайте заказы\nв одном удобном приложении.";
            description.Font = new Font("Segoe UI", 12);
            description.ForeColor = Color.Gray;
            description.Location = new Point(58, 200);
            description.Size = new Size(650, 55);
            Controls.Add(description);

            Button createOrder = CreateButton(
                "Оформить заказ", 60, 310);

            createOrder.Click += (s, e) =>
            {
                using (OrderForm form = new OrderForm())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        MessageBox.Show(
                            "Заказ успешно создан!",
                            "CourierService",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            };

            Button orders = CreateButton(
                "Список заказов", 60, 390);

            orders.Click += (s, e) =>
            {
                using (OrdersForm form = new OrdersForm())
                {
                    form.ShowDialog();
                }
            };

            Button about = CreateButton(
                "О программе", 60, 470);

            about.Click += (s, e) =>
            {
                using (AboutForm form = new AboutForm())
                {
                    form.ShowDialog();
                }
            };

            Label footer = new Label();
            footer.Text = "CourierService © 2026";
            footer.ForeColor = Color.Gray;
            footer.Font = new Font("Segoe UI", 9);
            footer.AutoSize = true;
            footer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            footer.Location = new Point(790, 570);
            Controls.Add(footer);
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(230, 55);
            button.BackColor = blue;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            Controls.Add(button);

            return button;
        }
    }
}
