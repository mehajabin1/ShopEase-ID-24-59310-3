using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;

namespace ShopEase.Forms
{
    /// <summary>
    /// Lab 10 - the Shop Owner's product management screen (CRUD with DataGridView).
    /// The form only reads inputs and shows results; all SQL is in ProductRepository.
    /// </summary>
    public class ShopOwnerForm : Form
    {
        // ---- data given by the start screen (Lab 05: data into a form = constructor) ----
        private readonly int shopId;
        private readonly string shopName;
        private readonly string ownerName;
        private readonly ProductRepository productRepository = new ProductRepository();

        // ---- controls (every control has a meaningful name + prefix) ----
        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuFile, mnuLogout, mnuReports, mnuLowStock;
        private Panel pnlHeader;
        private Label lblWelcome, lblOwner;
        private GroupBox grpDetails;
        private TextBox txtProductId, txtName, txtBrand, txtSearch;
        private ComboBox cmbCategory;
        private NumericUpDown nudPrice, nudStock, nudMinStock;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgvProducts;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus, lblLowStock;
        private ErrorProvider errorProvider;

        public ShopOwnerForm(int shopId, string shopName, string ownerName)
        {
            this.shopId = shopId;
            this.shopName = shopName;
            this.ownerName = ownerName;
            BuildUi();
            this.Load += ShopOwnerForm_Load;
        }

        // =====================================================================
        //  UI (built in code so the project has no hand-edited Designer file)
        // =====================================================================
        private void BuildUi()
        {
            this.Text = "ShopEase - Shop Owner (Lab 10 CRUD)";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1040, 640);
            this.MinimumSize = new Size(900, 560);
            this.Font = new Font("Segoe UI", 9.5F);

            errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            // ---- menu ----
            menuStrip = new MenuStrip { Name = "menuStrip" };
            mnuFile = new ToolStripMenuItem("&File") { Name = "mnuFile" };
            mnuLogout = new ToolStripMenuItem("&Log out") { Name = "mnuLogout" };
            mnuReports = new ToolStripMenuItem("&Reports") { Name = "mnuReports" };
            mnuLowStock = new ToolStripMenuItem("Show &low-stock products") { Name = "mnuLowStock" };
            mnuFile.DropDownItems.Add(mnuLogout);
            mnuReports.DropDownItems.Add(mnuLowStock);
            menuStrip.Items.Add(mnuFile);
            menuStrip.Items.Add(mnuReports);
            mnuLogout.Click += mnuLogout_Click;
            mnuLowStock.Click += mnuLowStock_Click;

            // ---- header ----
            pnlHeader = new Panel { Name = "pnlHeader", Dock = DockStyle.Top, Height = 64, BackColor = Color.Navy };
            lblWelcome = new Label { Name = "lblWelcome", ForeColor = Color.White, AutoSize = true,
                                     Font = new Font("Segoe UI", 15F, FontStyle.Bold), Location = new Point(14, 6) };
            lblOwner = new Label { Name = "lblOwner", ForeColor = Color.White, AutoSize = true,
                                   Location = new Point(16, 38) };
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblOwner);

            // ---- details group box ----
            grpDetails = new GroupBox { Name = "grpDetails", Text = "Product details",
                                        Location = new Point(12, 100), Size = new Size(340, 470),
                                        Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left };

            AddLabel(grpDetails, "Product ID", 15, 32);
            txtProductId = new TextBox { Name = "txtProductId", ReadOnly = true, Location = new Point(130, 29), Width = 190, BackColor = SystemColors.Control };

            AddLabel(grpDetails, "Name *", 15, 70);
            txtName = new TextBox { Name = "txtName", Location = new Point(130, 67), Width = 190, MaxLength = 100 };

            AddLabel(grpDetails, "Brand", 15, 108);
            txtBrand = new TextBox { Name = "txtBrand", Location = new Point(130, 105), Width = 190, MaxLength = 50 };

            AddLabel(grpDetails, "Category *", 15, 146);
            cmbCategory = new ComboBox { Name = "cmbCategory", DropDownStyle = ComboBoxStyle.DropDownList,
                                         Location = new Point(130, 143), Width = 190 };

            AddLabel(grpDetails, "Price (Tk) *", 15, 184);
            nudPrice = new NumericUpDown { Name = "nudPrice", DecimalPlaces = 2, Maximum = 1000000, Minimum = 0,
                                           ThousandsSeparator = true, Location = new Point(130, 181), Width = 190 };

            AddLabel(grpDetails, "Stock *", 15, 222);
            nudStock = new NumericUpDown { Name = "nudStock", Maximum = 100000, Minimum = 0,
                                           Location = new Point(130, 219), Width = 190 };

            AddLabel(grpDetails, "Min. stock *", 15, 260);
            nudMinStock = new NumericUpDown { Name = "nudMinStock", Maximum = 100000, Minimum = 0, Value = 5,
                                              Location = new Point(130, 257), Width = 190 };

            btnAdd = new Button { Name = "btnAdd", Text = "Add", Location = new Point(15, 320), Size = new Size(150, 36) };
            btnUpdate = new Button { Name = "btnUpdate", Text = "Update", Location = new Point(175, 320), Size = new Size(145, 36) };
            btnDelete = new Button { Name = "btnDelete", Text = "Delete", Location = new Point(15, 366), Size = new Size(150, 36) };
            btnClear = new Button { Name = "btnClear", Text = "Clear", Location = new Point(175, 366), Size = new Size(145, 36) };
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            grpDetails.Controls.AddRange(new Control[] {
                txtProductId, txtName, txtBrand, cmbCategory, nudPrice, nudStock, nudMinStock,
                btnAdd, btnUpdate, btnDelete, btnClear });

            // ---- search + grid ----
            Label lblSearch = new Label { Text = "Search (name or brand):", AutoSize = true, Location = new Point(368, 106) };
            txtSearch = new TextBox { Name = "txtSearch", Location = new Point(530, 102), Width = 300,
                                      Anchor = AnchorStyles.Top | AnchorStyles.Left };
            txtSearch.TextChanged += txtSearch_TextChanged;

            dgvProducts = new DataGridView
            {
                Name = "dgvProducts",
                Location = new Point(368, 136),
                Size = new Size(660, 434),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                // the six grid settings from Lab 06
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;

            // ---- status bar ----
            statusStrip = new StatusStrip { Name = "statusStrip" };
            lblStatus = new ToolStripStatusLabel { Name = "lblStatus" };
            lblLowStock = new ToolStripStatusLabel { Name = "lblLowStock", ForeColor = Color.Firebrick };
            statusStrip.Items.Add(lblStatus);
            statusStrip.Items.Add(lblLowStock);

            // order matters for docking: add fill/anchored controls first, docked ones last
            this.Controls.Add(grpDetails);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(dgvProducts);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(statusStrip);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private static void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(x, y) });
        }

        // =====================================================================
        //  READ - load the ComboBox and the grid
        // =====================================================================
        private void ShopOwnerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = shopName + " - Product Management";
            lblOwner.Text = "Logged in as " + ownerName + " (Shop Owner)";
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                cmbCategory.DataSource = productRepository.GetCategories();
                cmbCategory.DisplayMember = "CategoryName";   // what the user sees
                cmbCategory.ValueMember = "CategoryId";       // what the code uses
                cmbCategory.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                DataTable products = productRepository.GetByShop(shopId, txtSearch.Text.Trim());
                dgvProducts.DataSource = products;

                dgvProducts.Columns["CategoryId"].Visible = false;      // needed by code, not by people
                dgvProducts.Columns["ProductId"].HeaderText = "ID";
                dgvProducts.Columns["ProductName"].HeaderText = "Product";
                dgvProducts.Columns["CategoryName"].HeaderText = "Category";
                dgvProducts.Columns["MinStock"].HeaderText = "Min. stock";
                dgvProducts.Columns["AddedOn"].HeaderText = "Added on";
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
                dgvProducts.Columns["AddedOn"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                dgvProducts.Columns["ProductId"].FillWeight = 40;
                dgvProducts.Columns["ProductName"].FillWeight = 180;

                int low = products.Select("Stock < MinStock").Length;
                lblStatus.Text = products.Rows.Count + " product(s)";
                lblLowStock.Text = low > 0 ? "  |  " + low + " product(s) below minimum stock" : "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Low-stock rows are painted light red
        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            if (row.Cells["Stock"].Value == null || row.Cells["MinStock"].Value == null) return;
            if ((int)row.Cells["Stock"].Value < (int)row.Cells["MinStock"].Value)
                e.CellStyle.BackColor = Color.MistyRose;
        }

        // Search while typing (parameterized LIKE inside the repository)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // Clicking a row copies its values into the inputs (ready for Update / Delete)
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // header row clicked
            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            txtProductId.Text = row.Cells["ProductId"].Value.ToString();
            txtName.Text = row.Cells["ProductName"].Value.ToString();
            txtBrand.Text = row.Cells["Brand"].Value == DBNull.Value ? "" : row.Cells["Brand"].Value.ToString();
            cmbCategory.SelectedValue = row.Cells["CategoryId"].Value;
            nudPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
            nudStock.Value = Convert.ToInt32(row.Cells["Stock"].Value);
            nudMinStock.Value = Convert.ToInt32(row.Cells["MinStock"].Value);
            errorProvider.Clear();
        }

        // =====================================================================
        //  CREATE / UPDATE / DELETE
        // =====================================================================
        // Build a Product from the inputs. The Product class throws ArgumentException
        // if a value is not allowed.
        private Product ReadProductFromForm()
        {
            if (cmbCategory.SelectedIndex < 0)
                throw new ArgumentException("Please choose a category.");

            Product p = new Product();
            p.ShopId = shopId;                                  // always the LOGGED-IN owner's shop
            p.Name = txtName.Text;
            p.Brand = txtBrand.Text.Trim();
            p.CategoryId = (int)cmbCategory.SelectedValue;
            p.Price = nudPrice.Value;
            p.Stock = (int)nudStock.Value;
            p.MinStock = (int)nudMinStock.Value;
            if (txtProductId.Text != "") p.ProductId = int.Parse(txtProductId.Text);
            return p;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtProductId.Text != "")
            {
                MessageBox.Show("This product already exists. Click 'Clear' first to add a new one.",
                                "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Product p = ReadProductFromForm();
                productRepository.Add(p);
                MessageBox.Show("'" + p.Name + "' was added.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProducts();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtProductId.Text == "")
            {
                MessageBox.Show("Click a product in the table first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Product p = ReadProductFromForm();
                if (productRepository.Update(p) == 1)
                {
                    MessageBox.Show("'" + p.Name + "' was updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Nothing was updated. The product was not found in your shop.",
                                    "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtProductId.Text == "")
            {
                MessageBox.Show("Click a product in the table first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult answer = MessageBox.Show("Delete '" + txtName.Text + "'?", "Confirm delete",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                productRepository.Delete(int.Parse(txtProductId.Text), shopId);
                ClearForm();
                LoadProducts();
            }
            catch (SqlException ex) when (ex.Number == 547)   // 547 = FOREIGN KEY conflict
            {
                MessageBox.Show("This product already appears in customer orders, so it cannot be deleted.\n" +
                                "Set its stock to 0 instead.", "Cannot delete",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            errorProvider.Clear();
            txtProductId.Clear();
            txtName.Clear();
            txtBrand.Clear();
            cmbCategory.SelectedIndex = -1;
            nudPrice.Value = 0;
            nudStock.Value = 0;
            nudMinStock.Value = 5;
            txtName.Focus();
        }

        // =====================================================================
        //  Menus
        // =====================================================================
        private void mnuLowStock_Click(object sender, EventArgs e)
        {
            string list = "";
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if ((int)row.Cells["Stock"].Value < (int)row.Cells["MinStock"].Value)
                    list += "- " + row.Cells["ProductName"].Value + " (stock " + row.Cells["Stock"].Value + ")\n";
            }
            MessageBox.Show(list == "" ? "All products have enough stock." : list,
                            "Low-stock products", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to log out?", "Logout",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes) this.Close();   // OwnerPickerForm shows itself again
        }
    }
}
