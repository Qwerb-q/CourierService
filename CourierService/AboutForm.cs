
using System.Drawing;
using System.Windows.Forms;

namespace CourierService
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "О программе";
            Size = new Size(450, 300);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label title = new Label();
            title.Text = "CourierService";
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(43, 110, 190);
            title.Location = new Point(65, 40);
            title.AutoSize = true;
            Controls.Add(title);
            Label developer = new Label();
            developer.Text = "Разработчик: таисия";
            developer.Font = new Font("Segoe UI", 9);
            developer.ForeColor = Color.Gray;
            developer.Location = new Point(65, 255);
            developer.AutoSize = true;
            Controls.Add(developer);

            Label info = new Label();
            info.Text =
                "Система управления курьерской службой.\n\n" +
                "Приложение позволяет оформлять заказы,\n" +
                "просматривать список отправлений и\n" +
                "управлять информацией о доставке.\n\n" +
                "Учебный проект на языке C#.";
            info.Font = new Font("Segoe UI", 11);
            info.Location = new Point(65, 105);
            info.Size = new Size(330, 130);
            Controls.Add(info);
            Label version = new Label();
            version.Text = "Версия программы: 1.1";
            version.Font = new Font("Segoe UI", 9);
            version.ForeColor = Color.Gray;
            version.Location = new Point(65, 235);
            version.AutoSize = true;
            Controls.Add(version);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // AboutForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "AboutForm";
            this.Load += new System.EventHandler(this.AboutForm_Load);
            this.ResumeLayout(false);

        }

        private void AboutForm_Load(object sender, System.EventArgs e)
        {

        }
    }
}
