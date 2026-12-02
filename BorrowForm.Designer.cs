#nullable disable
namespace LibraryApp
{
    partial class BorrowForm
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
            System.Windows.Forms.DataGridViewCellStyle sty_gridTickets_hdr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridTickets_cell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_colBorrow = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_colDue = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridDetails_hdr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridDetails_cell = new System.Windows.Forms.DataGridViewCellStyle();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCreate = new System.Windows.Forms.TableLayoutPanel();
            this.lblCreateTitle = new System.Windows.Forms.Label();
            this.barCreate = new System.Windows.Forms.Panel();
            this.lblReader = new System.Windows.Forms.Label();
            this.cboReader = new System.Windows.Forms.ComboBox();
            this.tblDates = new System.Windows.Forms.TableLayoutPanel();
            this.lblBorrowDate = new System.Windows.Forms.Label();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dpBorrow = new System.Windows.Forms.DateTimePicker();
            this.dpDue = new System.Windows.Forms.DateTimePicker();
            this.lblPick = new System.Windows.Forms.Label();
            this.lstBooks = new System.Windows.Forms.ListBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.tblRight = new System.Windows.Forms.TableLayoutPanel();
            this.tblSearch = new System.Windows.Forms.TableLayoutPanel();
            this.txtReader = new System.Windows.Forms.TextBox();
            this.chkOutstanding = new System.Windows.Forms.CheckBox();
            this.btnSearchTicket = new System.Windows.Forms.Button();
            this.gridTickets = new System.Windows.Forms.DataGridView();
            this.colTicketId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReader = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBorrow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBooks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDetail = new System.Windows.Forms.Label();
            this.gridDetails = new System.Windows.Forms.DataGridView();
            this.colDetailBook = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCondition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblReturn = new System.Windows.Forms.TableLayoutPanel();
            this.lblCondition = new System.Windows.Forms.Label();
            this.txtCondition = new System.Windows.Forms.TextBox();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridTickets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).BeginInit();
            this.tblMain.SuspendLayout();
            this.pnlCreate.SuspendLayout();
            this.barCreate.SuspendLayout();
            this.tblDates.SuspendLayout();
            this.tblRight.SuspendLayout();
            this.tblSearch.SuspendLayout();
            this.tblReturn.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMain
            // 
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Padding = new System.Windows.Forms.Padding(20);
            this.tblMain.ColumnCount = 2;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340));
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.RowCount = 2;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28));
            this.tblMain.Name = "tblMain";
            this.tblMain.TabIndex = 0;
            this.tblMain.Controls.Add(this.pnlCreate, 0, 0);
            this.tblMain.Controls.Add(this.tblRight, 1, 0);
            this.tblMain.Controls.Add(this.lblStatus, 0, 1);
            this.tblMain.SetColumnSpan(this.lblStatus, 2);
            // 
            // pnlCreate
            // 
            this.pnlCreate.BackColor = System.Drawing.Color.White;
            this.pnlCreate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCreate.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCreate.AutoScroll = true;
            this.pnlCreate.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlCreate.ColumnCount = 1;
            this.pnlCreate.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlCreate.RowCount = 8;
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlCreate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlCreate.Name = "pnlCreate";
            this.pnlCreate.TabIndex = 0;
            this.pnlCreate.Controls.Add(this.lblCreateTitle, 0, 0);
            this.pnlCreate.Controls.Add(this.barCreate, 0, 1);
            this.pnlCreate.Controls.Add(this.lblReader, 0, 2);
            this.pnlCreate.Controls.Add(this.cboReader, 0, 3);
            this.pnlCreate.Controls.Add(this.tblDates, 0, 4);
            this.pnlCreate.Controls.Add(this.lblPick, 0, 5);
            this.pnlCreate.Controls.Add(this.lstBooks, 0, 6);
            this.pnlCreate.Controls.Add(this.btnCreate, 0, 7);
            // 
            // lblCreateTitle
            // 
            this.lblCreateTitle.AutoSize = true;
            this.lblCreateTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCreateTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCreateTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblCreateTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblCreateTitle.Text = "LẬP PHIẾU MƯỢN";
            this.lblCreateTitle.Name = "lblCreateTitle";
            this.lblCreateTitle.TabIndex = 0;
            // 
            // barCreate
            // 
            this.barCreate.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.barCreate.Size = new System.Drawing.Size(36, 3);
            this.barCreate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.barCreate.Margin = new System.Windows.Forms.Padding(0, 4, 0, 14);
            this.barCreate.Name = "barCreate";
            this.barCreate.TabIndex = 1;
            // 
            // lblReader
            // 
            this.lblReader.AutoSize = true;
            this.lblReader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReader.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblReader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblReader.Text = "Độc giả";
            this.lblReader.Name = "lblReader";
            this.lblReader.TabIndex = 2;
            // 
            // cboReader
            // 
            this.cboReader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboReader.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReader.FormattingEnabled = true;
            this.cboReader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cboReader.Size = new System.Drawing.Size(200, 27);
            this.cboReader.DisplayMember = "Display";
            this.cboReader.ValueMember = "Id";
            this.cboReader.Name = "cboReader";
            this.cboReader.TabIndex = 3;
            // 
            // tblDates
            // 
            this.tblDates.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tblDates.AutoSize = true;
            this.tblDates.Margin = new System.Windows.Forms.Padding(0);
            this.tblDates.Size = new System.Drawing.Size(200, 50);
            this.tblDates.ColumnCount = 3;
            this.tblDates.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDates.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10));
            this.tblDates.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDates.RowCount = 2;
            this.tblDates.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblDates.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblDates.Name = "tblDates";
            this.tblDates.TabIndex = 4;
            this.tblDates.Controls.Add(this.lblBorrowDate, 0, 0);
            this.tblDates.Controls.Add(this.lblDueDate, 2, 0);
            this.tblDates.Controls.Add(this.dpBorrow, 0, 1);
            this.tblDates.Controls.Add(this.dpDue, 2, 1);
            // 
            // lblBorrowDate
            // 
            this.lblBorrowDate.AutoSize = true;
            this.lblBorrowDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBorrowDate.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBorrowDate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBorrowDate.Text = "Ngày mượn";
            this.lblBorrowDate.Name = "lblBorrowDate";
            this.lblBorrowDate.TabIndex = 0;
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDueDate.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblDueDate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblDueDate.Text = "Hạn trả";
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.TabIndex = 1;
            // 
            // dpBorrow
            // 
            this.dpBorrow.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dpBorrow.CustomFormat = "dd/MM/yyyy";
            this.dpBorrow.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpBorrow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dpBorrow.Size = new System.Drawing.Size(100, 27);
            this.dpBorrow.Name = "dpBorrow";
            this.dpBorrow.TabIndex = 2;
            // 
            // dpDue
            // 
            this.dpDue.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dpDue.CustomFormat = "dd/MM/yyyy";
            this.dpDue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpDue.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.dpDue.Size = new System.Drawing.Size(100, 27);
            this.dpDue.Name = "dpDue";
            this.dpDue.TabIndex = 3;
            // 
            // lblPick
            // 
            this.lblPick.AutoSize = true;
            this.lblPick.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPick.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblPick.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblPick.Text = "Chọn sách (bấm để chọn / bỏ chọn nhiều cuốn)";
            this.lblPick.Name = "lblPick";
            this.lblPick.TabIndex = 5;
            // 
            // lstBooks
            // 
            this.lstBooks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstBooks.DisplayMember = "Display";
            this.lstBooks.FormattingEnabled = true;
            this.lstBooks.IntegralHeight = false;
            this.lstBooks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lstBooks.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstBooks.Size = new System.Drawing.Size(200, 100);
            this.lstBooks.ValueMember = "Id";
            this.lstBooks.Name = "lstBooks";
            this.lstBooks.TabIndex = 6;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreate.Text = "Lập phiếu mượn";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.Size = new System.Drawing.Size(200, 40);
            this.btnCreate.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnCreate.Margin = new System.Windows.Forms.Padding(0);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.TabIndex = 7;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // tblRight
            // 
            this.tblRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblRight.Margin = new System.Windows.Forms.Padding(0);
            this.tblRight.ColumnCount = 1;
            this.tblRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRight.RowCount = 5;
            this.tblRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42));
            this.tblRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tblRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30));
            this.tblRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tblRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48));
            this.tblRight.Name = "tblRight";
            this.tblRight.TabIndex = 1;
            this.tblRight.Controls.Add(this.tblSearch, 0, 0);
            this.tblRight.Controls.Add(this.gridTickets, 0, 1);
            this.tblRight.Controls.Add(this.lblDetail, 0, 2);
            this.tblRight.Controls.Add(this.gridDetails, 0, 3);
            this.tblRight.Controls.Add(this.tblReturn, 0, 4);
            // 
            // tblSearch
            // 
            this.tblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSearch.Margin = new System.Windows.Forms.Padding(0);
            this.tblSearch.ColumnCount = 3;
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110));
            this.tblSearch.RowCount = 1;
            this.tblSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearch.Name = "tblSearch";
            this.tblSearch.TabIndex = 0;
            this.tblSearch.Controls.Add(this.txtReader, 0, 0);
            this.tblSearch.Controls.Add(this.chkOutstanding, 1, 0);
            this.tblSearch.Controls.Add(this.btnSearchTicket, 2, 0);
            // 
            // txtReader
            // 
            this.txtReader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtReader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtReader.Size = new System.Drawing.Size(200, 27);
            this.txtReader.Name = "txtReader";
            this.txtReader.TabIndex = 0;
            this.txtReader.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtReader_KeyDown);
            // 
            // chkOutstanding
            // 
            this.chkOutstanding.AutoSize = true;
            this.chkOutstanding.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkOutstanding.Margin = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.chkOutstanding.Text = "Chỉ phiếu chưa trả hết";
            this.chkOutstanding.UseVisualStyleBackColor = true;
            this.chkOutstanding.Name = "chkOutstanding";
            this.chkOutstanding.TabIndex = 1;
            this.chkOutstanding.Click += new System.EventHandler(this.chkOutstanding_Click);
            // 
            // btnSearchTicket
            // 
            this.btnSearchTicket.BackColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.btnSearchTicket.ForeColor = System.Drawing.Color.White;
            this.btnSearchTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchTicket.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSearchTicket.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchTicket.Text = "Tìm phiếu";
            this.btnSearchTicket.UseVisualStyleBackColor = false;
            this.btnSearchTicket.FlatAppearance.BorderSize = 0;
            this.btnSearchTicket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearchTicket.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnSearchTicket.Name = "btnSearchTicket";
            this.btnSearchTicket.TabIndex = 2;
            this.btnSearchTicket.Click += new System.EventHandler(this.btnSearchTicket_Click);
            // 
            // gridTickets
            // 
            sty_gridTickets_hdr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_gridTickets_hdr.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridTickets_hdr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            sty_gridTickets_hdr.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridTickets_hdr.SelectionBackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridTickets_hdr.SelectionForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridTickets_hdr.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            sty_gridTickets_cell.BackColor = System.Drawing.Color.White;
            sty_gridTickets_cell.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_gridTickets_cell.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_gridTickets_cell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 247);
            sty_gridTickets_cell.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_colBorrow.Format = "dd/MM/yyyy";
            sty_colDue.Format = "dd/MM/yyyy";
            this.gridTickets.AllowUserToAddRows = false;
            this.gridTickets.AllowUserToDeleteRows = false;
            this.gridTickets.AllowUserToResizeRows = false;
            this.gridTickets.AutoGenerateColumns = false;
            this.gridTickets.BackgroundColor = System.Drawing.Color.White;
            this.gridTickets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridTickets.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridTickets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridTickets.ColumnHeadersDefaultCellStyle = sty_gridTickets_hdr;
            this.gridTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridTickets.ColumnHeadersHeight = 34;
            this.gridTickets.DefaultCellStyle = sty_gridTickets_cell;
            this.gridTickets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTickets.EnableHeadersVisualStyles = false;
            this.gridTickets.GridColor = System.Drawing.Color.FromArgb(227, 231, 239);
            this.gridTickets.MultiSelect = false;
            this.gridTickets.ReadOnly = true;
            this.gridTickets.RowHeadersVisible = false;
            this.gridTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTickets.RowTemplate.Height = 28;
            this.gridTickets.Margin = new System.Windows.Forms.Padding(0);
            this.gridTickets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTicketId, this.colReader, this.colBorrow, this.colDue, this.colBooks, this.colStatus });
            this.gridTickets.Name = "gridTickets";
            this.gridTickets.TabIndex = 1;
            this.gridTickets.SelectionChanged += new System.EventHandler(this.gridTickets_SelectionChanged);
            // 
            // colTicketId
            // 
            this.colTicketId.DataPropertyName = "Id";
            this.colTicketId.HeaderText = "Phiếu";
            this.colTicketId.ReadOnly = true;
            this.colTicketId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTicketId.Width = 60;
            this.colTicketId.Name = "colTicketId";
            // 
            // colReader
            // 
            this.colReader.DataPropertyName = "ReaderName";
            this.colReader.HeaderText = "Độc giả";
            this.colReader.ReadOnly = true;
            this.colReader.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colReader.Width = 150;
            this.colReader.Name = "colReader";
            // 
            // colBorrow
            // 
            this.colBorrow.DataPropertyName = "BorrowDate";
            this.colBorrow.HeaderText = "Ngày mượn";
            this.colBorrow.ReadOnly = true;
            this.colBorrow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBorrow.Width = 100;
            this.colBorrow.DefaultCellStyle = sty_colBorrow;
            this.colBorrow.Name = "colBorrow";
            // 
            // colDue
            // 
            this.colDue.DataPropertyName = "DueDate";
            this.colDue.HeaderText = "Hạn trả";
            this.colDue.ReadOnly = true;
            this.colDue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDue.Width = 100;
            this.colDue.DefaultCellStyle = sty_colDue;
            this.colDue.Name = "colDue";
            // 
            // colBooks
            // 
            this.colBooks.DataPropertyName = "BookTitles";
            this.colBooks.HeaderText = "Sách";
            this.colBooks.ReadOnly = true;
            this.colBooks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBooks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colBooks.FillWeight = 100F;
            this.colBooks.MinimumWidth = 80;
            this.colBooks.Name = "colBooks";
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.Width = 100;
            this.colStatus.Name = "colStatus";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDetail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDetail.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblDetail.Margin = new System.Windows.Forms.Padding(0);
            this.lblDetail.Text = "Chi tiết phiếu đã chọn";
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.TabIndex = 2;
            // 
            // gridDetails
            // 
            sty_gridDetails_hdr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_gridDetails_hdr.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridDetails_hdr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            sty_gridDetails_hdr.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridDetails_hdr.SelectionBackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridDetails_hdr.SelectionForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridDetails_hdr.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            sty_gridDetails_cell.BackColor = System.Drawing.Color.White;
            sty_gridDetails_cell.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_gridDetails_cell.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_gridDetails_cell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 247);
            sty_gridDetails_cell.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.gridDetails.AllowUserToAddRows = false;
            this.gridDetails.AllowUserToDeleteRows = false;
            this.gridDetails.AllowUserToResizeRows = false;
            this.gridDetails.AutoGenerateColumns = false;
            this.gridDetails.BackgroundColor = System.Drawing.Color.White;
            this.gridDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridDetails.ColumnHeadersDefaultCellStyle = sty_gridDetails_hdr;
            this.gridDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridDetails.ColumnHeadersHeight = 34;
            this.gridDetails.DefaultCellStyle = sty_gridDetails_cell;
            this.gridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetails.EnableHeadersVisualStyles = false;
            this.gridDetails.GridColor = System.Drawing.Color.FromArgb(227, 231, 239);
            this.gridDetails.MultiSelect = false;
            this.gridDetails.ReadOnly = true;
            this.gridDetails.RowHeadersVisible = false;
            this.gridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetails.RowTemplate.Height = 28;
            this.gridDetails.Margin = new System.Windows.Forms.Padding(0);
            this.gridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colDetailBook, this.colReturnDate, this.colCondition });
            this.gridDetails.Name = "gridDetails";
            this.gridDetails.TabIndex = 3;
            // 
            // colDetailBook
            // 
            this.colDetailBook.DataPropertyName = "BookTitle";
            this.colDetailBook.HeaderText = "Sách";
            this.colDetailBook.ReadOnly = true;
            this.colDetailBook.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDetailBook.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDetailBook.FillWeight = 100F;
            this.colDetailBook.MinimumWidth = 80;
            this.colDetailBook.Name = "colDetailBook";
            // 
            // colReturnDate
            // 
            this.colReturnDate.DataPropertyName = "ReturnText";
            this.colReturnDate.HeaderText = "Ngày trả";
            this.colReturnDate.ReadOnly = true;
            this.colReturnDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colReturnDate.Width = 120;
            this.colReturnDate.Name = "colReturnDate";
            // 
            // colCondition
            // 
            this.colCondition.DataPropertyName = "ReturnCondition";
            this.colCondition.HeaderText = "Tình trạng khi trả";
            this.colCondition.ReadOnly = true;
            this.colCondition.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCondition.Width = 200;
            this.colCondition.Name = "colCondition";
            // 
            // tblReturn
            // 
            this.tblReturn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblReturn.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tblReturn.ColumnCount = 3;
            this.tblReturn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblReturn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblReturn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150));
            this.tblReturn.RowCount = 1;
            this.tblReturn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblReturn.Name = "tblReturn";
            this.tblReturn.TabIndex = 4;
            this.tblReturn.Controls.Add(this.lblCondition, 0, 0);
            this.tblReturn.Controls.Add(this.txtCondition, 1, 0);
            this.tblReturn.Controls.Add(this.btnReturn, 2, 0);
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCondition.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblCondition.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCondition.Text = "Tình trạng khi trả:";
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.TabIndex = 0;
            // 
            // txtCondition
            // 
            this.txtCondition.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtCondition.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtCondition.Size = new System.Drawing.Size(200, 27);
            this.txtCondition.MaxLength = 100;
            this.txtCondition.Name = "txtCondition";
            this.txtCondition.TabIndex = 1;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.Text = "Trả sách đã chọn";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReturn.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.TabIndex = 2;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatus.Text = "Sẵn sàng";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 2;
            // 
            // BorrowForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mượn / Trả sách";
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tblMain);
            this.Name = "BorrowForm";
            this.Load += new System.EventHandler(this.BorrowForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridTickets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).EndInit();
            this.tblReturn.ResumeLayout(false);
            this.tblReturn.PerformLayout();
            this.tblSearch.ResumeLayout(false);
            this.tblSearch.PerformLayout();
            this.tblRight.ResumeLayout(false);
            this.tblRight.PerformLayout();
            this.tblDates.ResumeLayout(false);
            this.tblDates.PerformLayout();
            this.barCreate.ResumeLayout(false);
            this.barCreate.PerformLayout();
            this.pnlCreate.ResumeLayout(false);
            this.pnlCreate.PerformLayout();
            this.tblMain.ResumeLayout(false);
            this.tblMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.TableLayoutPanel pnlCreate;
        private System.Windows.Forms.Label lblCreateTitle;
        private System.Windows.Forms.Panel barCreate;
        private System.Windows.Forms.Label lblReader;
        private System.Windows.Forms.ComboBox cboReader;
        private System.Windows.Forms.TableLayoutPanel tblDates;
        private System.Windows.Forms.Label lblBorrowDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dpBorrow;
        private System.Windows.Forms.DateTimePicker dpDue;
        private System.Windows.Forms.Label lblPick;
        private System.Windows.Forms.ListBox lstBooks;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.TableLayoutPanel tblRight;
        private System.Windows.Forms.TableLayoutPanel tblSearch;
        private System.Windows.Forms.TextBox txtReader;
        private System.Windows.Forms.CheckBox chkOutstanding;
        private System.Windows.Forms.Button btnSearchTicket;
        private System.Windows.Forms.DataGridView gridTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReader;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBorrow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBooks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.DataGridView gridDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetailBook;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCondition;
        private System.Windows.Forms.TableLayoutPanel tblReturn;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.TextBox txtCondition;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Label lblStatus;
    }
}
