#nullable disable
namespace LibraryApp
{
    partial class CategoriesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle sty_gridCategories_hdr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridCategories_cell = new System.Windows.Forms.DataGridViewCellStyle();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.gridCategories = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblCatTitle = new System.Windows.Forms.Label();
            this.barCat = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.tblButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).BeginInit();
            this.tblMain.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.barCat.SuspendLayout();
            this.tblButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMain
            // 
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Padding = new System.Windows.Forms.Padding(20);
            this.tblMain.ColumnCount = 2;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260));
            this.tblMain.RowCount = 1;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.Name = "tblMain";
            this.tblMain.TabIndex = 0;
            this.tblMain.Controls.Add(this.gridCategories, 0, 0);
            this.tblMain.Controls.Add(this.pnlForm, 1, 0);
            // 
            // gridCategories
            // 
            sty_gridCategories_hdr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_gridCategories_hdr.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridCategories_hdr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            sty_gridCategories_hdr.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridCategories_hdr.SelectionBackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridCategories_hdr.SelectionForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridCategories_hdr.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            sty_gridCategories_cell.BackColor = System.Drawing.Color.White;
            sty_gridCategories_cell.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_gridCategories_cell.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_gridCategories_cell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 247);
            sty_gridCategories_cell.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.gridCategories.AllowUserToAddRows = false;
            this.gridCategories.AllowUserToDeleteRows = false;
            this.gridCategories.AllowUserToResizeRows = false;
            this.gridCategories.AutoGenerateColumns = false;
            this.gridCategories.BackgroundColor = System.Drawing.Color.White;
            this.gridCategories.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCategories.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridCategories.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridCategories.ColumnHeadersDefaultCellStyle = sty_gridCategories_hdr;
            this.gridCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridCategories.ColumnHeadersHeight = 34;
            this.gridCategories.DefaultCellStyle = sty_gridCategories_cell;
            this.gridCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCategories.EnableHeadersVisualStyles = false;
            this.gridCategories.GridColor = System.Drawing.Color.FromArgb(227, 231, 239);
            this.gridCategories.MultiSelect = false;
            this.gridCategories.ReadOnly = true;
            this.gridCategories.RowHeadersVisible = false;
            this.gridCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCategories.RowTemplate.Height = 28;
            this.gridCategories.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.gridCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colId, this.colName });
            this.gridCategories.Name = "gridCategories";
            this.gridCategories.TabIndex = 0;
            this.gridCategories.SelectionChanged += new System.EventHandler(this.gridCategories_SelectionChanged);
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Mã";
            this.colId.ReadOnly = true;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colId.Width = 70;
            this.colId.Name = "colId";
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "Tên thể loại";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.FillWeight = 100F;
            this.colName.MinimumWidth = 80;
            this.colName.Name = "colName";
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.Padding = new System.Windows.Forms.Padding(16);
            this.pnlForm.AutoScroll = true;
            this.pnlForm.ColumnCount = 1;
            this.pnlForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlForm.RowCount = 7;
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.TabIndex = 1;
            this.pnlForm.Controls.Add(this.lblCatTitle, 0, 0);
            this.pnlForm.Controls.Add(this.barCat, 0, 1);
            this.pnlForm.Controls.Add(this.lblName, 0, 2);
            this.pnlForm.Controls.Add(this.txtName, 0, 3);
            this.pnlForm.Controls.Add(this.tblButtons, 0, 4);
            this.pnlForm.Controls.Add(this.lblHint, 0, 5);
            // 
            // lblCatTitle
            // 
            this.lblCatTitle.AutoSize = true;
            this.lblCatTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCatTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCatTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblCatTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblCatTitle.Text = "THỂ LOẠI";
            this.lblCatTitle.Name = "lblCatTitle";
            this.lblCatTitle.TabIndex = 0;
            // 
            // barCat
            // 
            this.barCat.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.barCat.Size = new System.Drawing.Size(36, 3);
            this.barCat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.barCat.Margin = new System.Windows.Forms.Padding(0, 4, 0, 14);
            this.barCat.Name = "barCat";
            this.barCat.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblName.Text = "Tên thể loại";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 2;
            // 
            // txtName
            // 
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.txtName.Size = new System.Drawing.Size(200, 27);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 3;
            // 
            // tblButtons
            // 
            this.tblButtons.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tblButtons.Size = new System.Drawing.Size(200, 80);
            this.tblButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tblButtons.BackColor = System.Drawing.Color.Transparent;
            this.tblButtons.ColumnCount = 2;
            this.tblButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblButtons.RowCount = 2;
            this.tblButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44));
            this.tblButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36));
            this.tblButtons.Name = "tblButtons";
            this.tblButtons.TabIndex = 4;
            this.tblButtons.Controls.Add(this.btnAdd, 0, 0);
            this.tblButtons.Controls.Add(this.btnUpdate, 1, 0);
            this.tblButtons.Controls.Add(this.btnDelete, 0, 1);
            this.tblButtons.Controls.Add(this.btnClear, 1, 1);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 4, 8);
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Text = "Sửa";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 0, 0, 8);
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(214, 69, 69);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Text = "Làm mới";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 3;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblHint.Size = new System.Drawing.Size(200, 34);
            this.lblHint.Margin = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.Text = "Chọn một dòng trong bảng để sửa hoặc xóa.";
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 5;
            // 
            // CategoriesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý thể loại";
            this.MinimumSize = new System.Drawing.Size(620, 360);
            this.Controls.Add(this.tblMain);
            this.Name = "CategoriesForm";
            this.Load += new System.EventHandler(this.CategoriesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).EndInit();
            this.tblButtons.ResumeLayout(false);
            this.tblButtons.PerformLayout();
            this.barCat.ResumeLayout(false);
            this.barCat.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.tblMain.ResumeLayout(false);
            this.tblMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.DataGridView gridCategories;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.TableLayoutPanel pnlForm;
        private System.Windows.Forms.Label lblCatTitle;
        private System.Windows.Forms.Panel barCat;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TableLayoutPanel tblButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblHint;
    }
}
