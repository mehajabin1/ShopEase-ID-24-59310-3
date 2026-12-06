using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Data;

namespace ShopEase.Forms
{
    /// <summary>
    /// Start screen: choose which shop owner you work as.
    /// Opening two different owners is how we demonstrate DATA ISOLATION.
    /// </summary>
    public class OwnerPickerForm : Form
    {
        private readonly ShopRepository shopRepository = new ShopRepository();

        private Label lblTitle;
        private Label lblChoose;
        private ComboBox cmbShop;
        private Button btnOpen;
        private Button btnExit;

        public OwnerPickerForm()
        {
            BuildUi();
            this.Load += OwnerPickerForm_Load;
        }

        private void BuildUi()
        {
            this.Text = "ShopEase - Shop Owner Login (Lab 10)";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(420, 210);
            this.Font = new Font("Segoe UI", 10F);

            lblTitle = new Label { Name = "lblTitle", Text = "ShopEase", Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                                   ForeColor = Color.Navy, AutoSize = true, Location = new Point(20, 15) };
            lblChoose = new Label { Name = "lblChoose", Text = "Work as shop owner:", AutoSize = true, Location = new Point(22, 70) };
            cmbShop = new ComboBox { Name = "cmbShop", DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(25, 98), Width = 370 };
            btnOpen = new Button { Name = "btnOpen", Text = "Open dashboard", Location = new Point(25, 150), Size = new Size(150, 34) };
            btnExit = new Button { Name = "btnExit", Text = "Exit", Location = new Point(245, 150), Size = new Size(150, 34) };

            btnOpen.Click += btnOpen_Click;
            btnExit.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, lblChoose, cmbShop, btnOpen, btnExit });
            this.AcceptButton = btnOpen;
        }

        private void OwnerPickerForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable shops = shopRepository.GetActiveShops();
                shops.Columns.Add("Display", typeof(string), "ShopName + '  -  ' + FullName");
                cmbShop.DataSource = shops;
                cmbShop.DisplayMember = "Display";
                cmbShop.ValueMember = "ShopId";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot reach the database.\n\n" + ex.Message +
                                "\n\nRun database/schema.sql first.",
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnOpen.Enabled = false;
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (cmbShop.SelectedIndex < 0) return;

            DataRowView row = (DataRowView)cmbShop.SelectedItem;
            int shopId = Convert.ToInt32(row["ShopId"]);
            string shopName = row["ShopName"].ToString();
            string ownerName = row["FullName"].ToString();

            ShopOwnerForm dashboard = new ShopOwnerForm(shopId, shopName, ownerName);
            dashboard.FormClosed += (s, args) => { this.Show(); };   // logout -> come back here
            dashboard.Show();
            this.Hide();                                             // Hide, not Close (Lab 05)
        }
    }
}
