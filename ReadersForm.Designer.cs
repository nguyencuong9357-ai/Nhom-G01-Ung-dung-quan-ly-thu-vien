#nullable disable
namespace LibraryApp
{
    partial class ReadersForm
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
            System.Windows.Forms.DataGridViewCellStyle sty_gridReaders_hdr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridReaders_cell = new System.Windows.Forms.DataGridViewCellStyle();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.tblLeft = new System.Windows.Forms.TableLayoutPanel();
            this.tblSearch = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.gridReaders = new System.Windows.Forms.DataGridView();
            this.colCard = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblReaderTitle = new System.Windows.Forms.Label();
            this.barReader = new System.Windows.Forms.Panel();
            this.lblCard = new System.Windows.Forms.Label();
            this.txtCard = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.tblButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridReaders)).BeginInit();
            this.tblMain.SuspendLayout();
            this.tblLeft.SuspendLayout();
            this.tblSearch.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.barReader.SuspendLayout();
            this.tblButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMain
            // 
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Padding = new System.Windows.Forms.Padding(20);
            this.tblMain.ColumnCount = 2;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280));
            this.tblMain.RowCount = 1;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.Name = "tblMain";
            this.tblMain.TabIndex = 0;
            this.tblMain.Controls.Add(this.tblLeft, 0, 0);
            this.tblMain.Controls.Add(this.pnlForm, 1, 0);
            // 
            // tblLeft
            // 
            this.tblLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblLeft.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.tblLeft.ColumnCount = 1;
            this.tblLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLeft.RowCount = 2;
            this.tblLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40));
            this.tblLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLeft.Name = "tblLeft";
            this.tblLeft.TabIndex = 0;
            this.tblLeft.Controls.Add(this.tblSearch, 0, 0);
            this.tblLeft.Controls.Add(this.gridReaders, 0, 1);
            // 
            // tblSearch
            // 
            this.tblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSearch.Margin = new System.Windows.Forms.Padding(0);
            this.tblSearch.ColumnCount = 2;
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110));
            this.tblSearch.RowCount = 1;
            this.tblSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearch.Name = "tblSearch";
            this.tblSearch.TabIndex = 0;
            this.tblSearch.Controls.Add(this.txtSearch, 0, 0);
            this.tblSearch.Controls.Add(this.btnSearch, 1, 0);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtSearch.Size = new System.Drawing.Size(200, 27);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 0;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // gridReaders
            // 
            sty_gridReaders_hdr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_gridReaders_hdr.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridReaders_hdr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            sty_gridReaders_hdr.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridReaders_hdr.SelectionBackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridReaders_hdr.SelectionForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridReaders_hdr.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            sty_gridReaders_cell.BackColor = System.Drawing.Color.White;
            sty_gridReaders_cell.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_gridReaders_cell.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_gridReaders_cell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 247);
            sty_gridReaders_cell.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.gridReaders.AllowUserToAddRows = false;
            this.gridReaders.AllowUserToDeleteRows = false;
            this.gridReaders.AllowUserToResizeRows = false;
            this.gridReaders.AutoGenerateColumns = false;
            this.gridReaders.BackgroundColor = System.Drawing.Color.White;
            this.gridReaders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridReaders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridReaders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridReaders.ColumnHeadersDefaultCellStyle = sty_gridReaders_hdr;
            this.gridReaders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridReaders.ColumnHeadersHeight = 34;
            this.gridReaders.DefaultCellStyle = sty_gridReaders_cell;
            this.gridReaders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReaders.EnableHeadersVisualStyles = false;
            this.gridReaders.GridColor = System.Drawing.Color.FromArgb(227, 231, 239);
            this.gridReaders.MultiSelect = false;
            this.gridReaders.ReadOnly = true;
            this.gridReaders.RowHeadersVisible = false;
            this.gridReaders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridReaders.RowTemplate.Height = 28;
            this.gridReaders.Margin = new System.Windows.Forms.Padding(0);
            this.gridReaders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCard, this.colName, this.colPhone, this.colEmail });
            this.gridReaders.Name = "gridReaders";
            this.gridReaders.TabIndex = 1;
            this.gridReaders.SelectionChanged += new System.EventHandler(this.gridReaders_SelectionChanged);
            // 
            // colCard
            // 
            this.colCard.DataPropertyName = "CardNumber";
            this.colCard.HeaderText = "Mã thẻ";
            this.colCard.ReadOnly = true;
            this.colCard.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCard.Width = 90;
            this.colCard.Name = "colCard";
            // 
            // colName
            // 
            this.colName.DataPropertyName = "FullName";
            this.colName.HeaderText = "Họ tên";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.FillWeight = 100F;
            this.colName.MinimumWidth = 80;
            this.colName.Name = "colName";
            // 
            // colPhone
            // 
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.HeaderText = "Điện thoại";
            this.colPhone.ReadOnly = true;
            this.colPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.Width = 110;
            this.colPhone.Name = "colPhone";
            // 
            // colEmail
            // 
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.HeaderText = "Email";
            this.colEmail.ReadOnly = true;
            this.colEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colEmail.Width = 170;
            this.colEmail.Name = "colEmail";
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.Padding = new System.Windows.Forms.Padding(16);
            this.pnlForm.AutoScroll = true;
            this.pnlForm.ColumnCount = 1;
            this.pnlForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlForm.RowCount = 12;
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.TabIndex = 1;
            this.pnlForm.Controls.Add(this.lblReaderTitle, 0, 0);
            this.pnlForm.Controls.Add(this.barReader, 0, 1);
            this.pnlForm.Controls.Add(this.lblCard, 0, 2);
            this.pnlForm.Controls.Add(this.txtCard, 0, 3);
            this.pnlForm.Controls.Add(this.lblName, 0, 4);
            this.pnlForm.Controls.Add(this.txtName, 0, 5);
            this.pnlForm.Controls.Add(this.lblPhone, 0, 6);
            this.pnlForm.Controls.Add(this.txtPhone, 0, 7);
            this.pnlForm.Controls.Add(this.lblEmail, 0, 8);
            this.pnlForm.Controls.Add(this.txtEmail, 0, 9);
            this.pnlForm.Controls.Add(this.tblButtons, 0, 10);
            // 
            // lblReaderTitle
            // 
            this.lblReaderTitle.AutoSize = true;
            this.lblReaderTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblReaderTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblReaderTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblReaderTitle.Text = "THÔNG TIN ĐỘC GIẢ";
            this.lblReaderTitle.Name = "lblReaderTitle";
            this.lblReaderTitle.TabIndex = 0;
            // 
            // barReader
            // 
            this.barReader.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.barReader.Size = new System.Drawing.Size(36, 3);
            this.barReader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.barReader.Margin = new System.Windows.Forms.Padding(0, 4, 0, 14);
            this.barReader.Name = "barReader";
            this.barReader.TabIndex = 1;
            // 
            // lblCard
            // 
            this.lblCard.AutoSize = true;
            this.lblCard.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCard.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblCard.Text = "Mã thẻ";
            this.lblCard.Name = "lblCard";
            this.lblCard.TabIndex = 2;
            // 
            // txtCard
            // 
            this.txtCard.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtCard.Size = new System.Drawing.Size(200, 27);
            this.txtCard.MaxLength = 20;
            this.txtCard.Name = "txtCard";
            this.txtCard.TabIndex = 3;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblName.Text = "Họ tên";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtName.Size = new System.Drawing.Size(200, 27);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 5;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblPhone.Text = "Điện thoại";
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 6;
            // 
            // txtPhone
            // 
            this.txtPhone.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtPhone.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtPhone.Size = new System.Drawing.Size(200, 27);
            this.txtPhone.MaxLength = 15;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblEmail.Text = "Email";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 8;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.txtEmail.Size = new System.Drawing.Size(200, 27);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 9;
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
            this.tblButtons.TabIndex = 10;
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
            // ReadersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý độc giả";
            this.MinimumSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.tblMain);
            this.Name = "ReadersForm";
            this.Load += new System.EventHandler(this.ReadersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridReaders)).EndInit();
            this.tblButtons.ResumeLayout(false);
            this.tblButtons.PerformLayout();
            this.barReader.ResumeLayout(false);
            this.barReader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.tblSearch.ResumeLayout(false);
            this.tblSearch.PerformLayout();
            this.tblLeft.ResumeLayout(false);
            this.tblLeft.PerformLayout();
            this.tblMain.ResumeLayout(false);
            this.tblMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.TableLayoutPanel tblLeft;
        private System.Windows.Forms.TableLayoutPanel tblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView gridReaders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCard;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.TableLayoutPanel pnlForm;
        private System.Windows.Forms.Label lblReaderTitle;
        private System.Windows.Forms.Panel barReader;
        private System.Windows.Forms.Label lblCard;
        private System.Windows.Forms.TextBox txtCard;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TableLayoutPanel tblButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
    }
}
