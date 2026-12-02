#nullable disable
namespace LibraryApp
{
    partial class MainForm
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
            this.tblBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilter = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilterTitle = new System.Windows.Forms.Label();
            this.barFilter = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblFilterCat = new System.Windows.Forms.Label();
            this.lstFilter = new System.Windows.Forms.ListBox();
            this.lblSort = new System.Windows.Forms.Label();
            this.cboSort = new System.Windows.Forms.ComboBox();
            this.pnlCenter = new System.Windows.Forms.Panel();
            this.flowBooks = new LibraryApp.BufferedFlowPanel();
            this.pnlCountBar = new System.Windows.Forms.Panel();
            this.lblCrumb = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.barForm = new System.Windows.Forms.Panel();
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblBookAuthor = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblBookCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblBookQty = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblBookDesc = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblBookCover = new System.Windows.Forms.Label();
            this.tblCover = new System.Windows.Forms.TableLayoutPanel();
            this.picCover = new System.Windows.Forms.PictureBox();
            this.flowCoverBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPickCover = new System.Windows.Forms.Button();
            this.btnRemoveCover = new System.Windows.Forms.Button();
            this.tblButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progress = new System.Windows.Forms.ToolStripProgressBar();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.flowTop = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.btnReaders = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tblBody.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.barFilter.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            this.pnlCountBar.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.barForm.SuspendLayout();
            this.tblCover.SuspendLayout();
            this.flowCoverBtns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCover)).BeginInit();
            this.tblButtons.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.flowTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblBody
            // 
            this.tblBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
            this.tblBody.ColumnCount = 3;
            this.tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 235));
            this.tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 285));
            this.tblBody.RowCount = 1;
            this.tblBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblBody.Name = "tblBody";
            this.tblBody.TabIndex = 0;
            this.tblBody.Controls.Add(this.pnlFilter, 0, 0);
            this.tblBody.Controls.Add(this.pnlCenter, 1, 0);
            this.tblBody.Controls.Add(this.pnlForm, 2, 0);
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(16);
            this.pnlFilter.AutoScroll = true;
            this.pnlFilter.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlFilter.ColumnCount = 1;
            this.pnlFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlFilter.RowCount = 10;
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.TabIndex = 0;
            this.pnlFilter.Controls.Add(this.lblFilterTitle, 0, 0);
            this.pnlFilter.Controls.Add(this.barFilter, 0, 1);
            this.pnlFilter.Controls.Add(this.lblSearch, 0, 2);
            this.pnlFilter.Controls.Add(this.txtSearch, 0, 3);
            this.pnlFilter.Controls.Add(this.btnSearch, 0, 4);
            this.pnlFilter.Controls.Add(this.lblFilterCat, 0, 5);
            this.pnlFilter.Controls.Add(this.lstFilter, 0, 6);
            this.pnlFilter.Controls.Add(this.lblSort, 0, 7);
            this.pnlFilter.Controls.Add(this.cboSort, 0, 8);
            // 
            // lblFilterTitle
            // 
            this.lblFilterTitle.AutoSize = true;
            this.lblFilterTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFilterTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblFilterTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblFilterTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblFilterTitle.Text = "LỌC";
            this.lblFilterTitle.Name = "lblFilterTitle";
            this.lblFilterTitle.TabIndex = 0;
            // 
            // barFilter
            // 
            this.barFilter.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.barFilter.Size = new System.Drawing.Size(36, 3);
            this.barFilter.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.barFilter.Margin = new System.Windows.Forms.Padding(0, 4, 0, 14);
            this.barFilter.Name = "barFilter";
            this.barFilter.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblSearch.Text = "Tìm kiếm";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtSearch.Size = new System.Drawing.Size(180, 27);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 3;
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
            this.btnSearch.Size = new System.Drawing.Size(180, 34);
            this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 8, 0, 16);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblFilterCat
            // 
            this.lblFilterCat.AutoSize = true;
            this.lblFilterCat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFilterCat.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblFilterCat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblFilterCat.Text = "Thể loại";
            this.lblFilterCat.Name = "lblFilterCat";
            this.lblFilterCat.TabIndex = 5;
            // 
            // lstFilter
            // 
            this.lstFilter.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lstFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstFilter.DisplayMember = "Name";
            this.lstFilter.FormattingEnabled = true;
            this.lstFilter.IntegralHeight = false;
            this.lstFilter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.lstFilter.Size = new System.Drawing.Size(180, 150);
            this.lstFilter.ValueMember = "Id";
            this.lstFilter.Name = "lstFilter";
            this.lstFilter.TabIndex = 6;
            this.lstFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSort.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblSort.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblSort.Text = "Sắp xếp";
            this.lblSort.Name = "lblSort";
            this.lblSort.TabIndex = 7;
            // 
            // cboSort
            // 
            this.cboSort.Items.AddRange(new object[] { "Tên A → Z (mặc định)", "Tên Z → A", "Còn nhiều sách nhất", "Mới thêm nhất" });
            this.cboSort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSort.FormattingEnabled = true;
            this.cboSort.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboSort.Size = new System.Drawing.Size(180, 27);
            this.cboSort.SelectedIndex = 0;
            this.cboSort.Name = "cboSort";
            this.cboSort.TabIndex = 8;
            this.cboSort.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // pnlCenter
            // 
            this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.TabIndex = 1;
            this.pnlCenter.Controls.Add(this.flowBooks);
            this.pnlCenter.Controls.Add(this.pnlCountBar);
            // 
            // flowBooks  (danh sách thẻ sách)
            // 
            this.flowBooks.AutoScroll = true;
            this.flowBooks.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.flowBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowBooks.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowBooks.Margin = new System.Windows.Forms.Padding(0);
            this.flowBooks.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowBooks.WrapContents = true;
            this.flowBooks.Name = "flowBooks";
            this.flowBooks.TabIndex = 0;
            // 
            // pnlCountBar
            // 
            this.pnlCountBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCountBar.Size = new System.Drawing.Size(100, 28);
            this.pnlCountBar.Name = "pnlCountBar";
            this.pnlCountBar.TabIndex = 1;
            this.pnlCountBar.Controls.Add(this.lblCount);
            this.pnlCountBar.Controls.Add(this.lblCrumb);
            // 
            // lblCrumb
            // 
            this.lblCrumb.AutoSize = true;
            this.lblCrumb.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCrumb.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCrumb.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblCrumb.Text = "Trang chủ / Sách";
            this.lblCrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCrumb.Name = "lblCrumb";
            this.lblCrumb.TabIndex = 1;
            // 
            // lblCount
            // 
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCount.Text = "Hiển thị 0 cuốn sách";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCount.Name = "lblCount";
            this.lblCount.TabIndex = 0;
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.Padding = new System.Windows.Forms.Padding(16);
            this.pnlForm.AutoScroll = true;
            this.pnlForm.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.pnlForm.ColumnCount = 1;
            this.pnlForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlForm.RowCount = 17;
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
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.pnlForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.TabIndex = 2;
            this.pnlForm.Controls.Add(this.lblFormTitle, 0, 0);
            this.pnlForm.Controls.Add(this.barForm, 0, 1);
            this.pnlForm.Controls.Add(this.lblBookTitle, 0, 2);
            this.pnlForm.Controls.Add(this.txtTitle, 0, 3);
            this.pnlForm.Controls.Add(this.lblBookAuthor, 0, 4);
            this.pnlForm.Controls.Add(this.txtAuthor, 0, 5);
            this.pnlForm.Controls.Add(this.lblBookCategory, 0, 6);
            this.pnlForm.Controls.Add(this.cboCategory, 0, 7);
            this.pnlForm.Controls.Add(this.lblBookQty, 0, 8);
            this.pnlForm.Controls.Add(this.txtQuantity, 0, 9);
            this.pnlForm.Controls.Add(this.lblBookDesc, 0, 10);
            this.pnlForm.Controls.Add(this.txtDescription, 0, 11);
            this.pnlForm.Controls.Add(this.lblBookCover, 0, 12);
            this.pnlForm.Controls.Add(this.tblCover, 0, 13);
            this.pnlForm.Controls.Add(this.tblButtons, 0, 14);
            this.pnlForm.Controls.Add(this.lblHint, 0, 15);
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblFormTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblFormTitle.Text = "THÔNG TIN SÁCH";
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.TabIndex = 0;
            // 
            // barForm
            // 
            this.barForm.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.barForm.Size = new System.Drawing.Size(36, 3);
            this.barForm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.barForm.Margin = new System.Windows.Forms.Padding(0, 4, 0, 14);
            this.barForm.Name = "barForm";
            this.barForm.TabIndex = 1;
            // 
            // lblBookTitle
            // 
            this.lblBookTitle.AutoSize = true;
            this.lblBookTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBookTitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBookTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBookTitle.Text = "Tên sách";
            this.lblBookTitle.Name = "lblBookTitle";
            this.lblBookTitle.TabIndex = 2;
            // 
            // txtTitle
            // 
            this.txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtTitle.Size = new System.Drawing.Size(200, 27);
            this.txtTitle.MaxLength = 200;
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.TabIndex = 3;
            // 
            // lblBookAuthor
            // 
            this.lblBookAuthor.AutoSize = true;
            this.lblBookAuthor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBookAuthor.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBookAuthor.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBookAuthor.Text = "Tác giả";
            this.lblBookAuthor.Name = "lblBookAuthor";
            this.lblBookAuthor.TabIndex = 4;
            // 
            // txtAuthor
            // 
            this.txtAuthor.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtAuthor.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtAuthor.Size = new System.Drawing.Size(200, 27);
            this.txtAuthor.MaxLength = 100;
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.TabIndex = 5;
            // 
            // lblBookCategory
            // 
            this.lblBookCategory.AutoSize = true;
            this.lblBookCategory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBookCategory.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBookCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBookCategory.Text = "Thể loại";
            this.lblBookCategory.Name = "lblBookCategory";
            this.lblBookCategory.TabIndex = 6;
            // 
            // cboCategory
            // 
            this.cboCategory.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cboCategory.Size = new System.Drawing.Size(200, 27);
            this.cboCategory.DisplayMember = "Name";
            this.cboCategory.ValueMember = "Id";
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.TabIndex = 7;
            // 
            // lblBookQty
            // 
            this.lblBookQty.AutoSize = true;
            this.lblBookQty.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBookQty.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBookQty.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBookQty.Text = "Tổng số lượng";
            this.lblBookQty.Name = "lblBookQty";
            this.lblBookQty.TabIndex = 8;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtQuantity.Size = new System.Drawing.Size(200, 27);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.TabIndex = 9;
            // 
            // lblBookDesc
            // 
            this.lblBookDesc.AutoSize = true;
            this.lblBookDesc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBookDesc.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBookDesc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBookDesc.Text = "Mô tả (tùy chọn)";
            this.lblBookDesc.Name = "lblBookDesc";
            this.lblBookDesc.TabIndex = 10;
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.txtDescription.Multiline = true;
            this.txtDescription.AcceptsReturn = true;
            this.txtDescription.MaxLength = 500;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(200, 64);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 11;
            // 
            // lblBookCover
            // 
            this.lblBookCover.AutoSize = true;
            this.lblBookCover.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBookCover.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblBookCover.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblBookCover.Text = "Ảnh bìa (tùy chọn)";
            this.lblBookCover.Name = "lblBookCover";
            this.lblBookCover.TabIndex = 12;
            // 
            // tblCover
            // 
            this.tblCover.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tblCover.Size = new System.Drawing.Size(200, 92);
            this.tblCover.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.tblCover.BackColor = System.Drawing.Color.Transparent;
            this.tblCover.ColumnCount = 2;
            this.tblCover.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76));
            this.tblCover.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCover.RowCount = 1;
            this.tblCover.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCover.Name = "tblCover";
            this.tblCover.TabIndex = 13;
            this.tblCover.Controls.Add(this.picCover, 0, 0);
            this.tblCover.Controls.Add(this.flowCoverBtns, 1, 0);
            // 
            // picCover
            // 
            this.picCover.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            this.picCover.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCover.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCover.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.picCover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCover.TabStop = false;
            this.picCover.Name = "picCover";
            // 
            // flowCoverBtns
            // 
            this.flowCoverBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCoverBtns.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCoverBtns.Margin = new System.Windows.Forms.Padding(0);
            this.flowCoverBtns.WrapContents = false;
            this.flowCoverBtns.Name = "flowCoverBtns";
            this.flowCoverBtns.TabIndex = 1;
            this.flowCoverBtns.Controls.Add(this.btnPickCover);
            this.flowCoverBtns.Controls.Add(this.btnRemoveCover);
            // 
            // btnPickCover
            // 
            this.btnPickCover.BackColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.btnPickCover.ForeColor = System.Drawing.Color.White;
            this.btnPickCover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPickCover.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPickCover.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPickCover.Text = "Chọn ảnh...";
            this.btnPickCover.UseVisualStyleBackColor = false;
            this.btnPickCover.FlatAppearance.BorderSize = 0;
            this.btnPickCover.Size = new System.Drawing.Size(140, 36);
            this.btnPickCover.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnPickCover.Name = "btnPickCover";
            this.btnPickCover.TabIndex = 0;
            this.btnPickCover.Click += new System.EventHandler(this.btnPickCover_Click);
            // 
            // btnRemoveCover
            // 
            this.btnRemoveCover.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnRemoveCover.ForeColor = System.Drawing.Color.White;
            this.btnRemoveCover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveCover.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRemoveCover.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveCover.Text = "Bỏ ảnh";
            this.btnRemoveCover.UseVisualStyleBackColor = false;
            this.btnRemoveCover.FlatAppearance.BorderSize = 0;
            this.btnRemoveCover.Size = new System.Drawing.Size(140, 36);
            this.btnRemoveCover.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnRemoveCover.Name = "btnRemoveCover";
            this.btnRemoveCover.TabIndex = 1;
            this.btnRemoveCover.Click += new System.EventHandler(this.btnRemoveCover_Click);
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
            this.tblButtons.TabIndex = 14;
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
            this.lblHint.Text = "Bấm vào một thẻ sách để xem và sửa thông tin.";
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 15;
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus, this.progress, this.lblUser });
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Sẵn sàng";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Name = "lblStatus";
            // 
            // progress
            // 
            this.progress.Size = new System.Drawing.Size(120, 16);
            this.progress.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progress.Visible = false;
            this.progress.Name = "progress";
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblUser.Text = "";
            this.lblUser.Name = "lblUser";
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(24, 0, 16, 0);
            this.pnlTop.Size = new System.Drawing.Size(1240, 64);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.TabIndex = 2;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.flowTop);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTitle.Size = new System.Drawing.Size(260, 64);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "THƯ VIỆN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // 
            // flowTop
            // 
            this.flowTop.AutoSize = true;
            this.flowTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTop.BackColor = System.Drawing.Color.Transparent;
            this.flowTop.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowTop.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowTop.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.flowTop.WrapContents = false;
            this.flowTop.Name = "flowTop";
            this.flowTop.TabIndex = 1;
            this.flowTop.Controls.Add(this.btnBorrow);
            this.flowTop.Controls.Add(this.btnReaders);
            this.flowTop.Controls.Add(this.btnCategories);
            this.flowTop.Controls.Add(this.btnStats);
            this.flowTop.Controls.Add(this.btnExport);
            this.flowTop.Controls.Add(this.btnImport);
            this.flowTop.Controls.Add(this.btnLogout);
            // 
            // btnBorrow
            // 
            this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBorrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrow.Text = "Mượn / Trả";
            this.btnBorrow.UseVisualStyleBackColor = false;
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.Size = new System.Drawing.Size(110, 36);
            this.btnBorrow.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.TabIndex = 0;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // btnReaders
            // 
            this.btnReaders.BackColor = System.Drawing.Color.FromArgb(45, 79, 168);
            this.btnReaders.ForeColor = System.Drawing.Color.White;
            this.btnReaders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReaders.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReaders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReaders.Text = "Độc giả";
            this.btnReaders.UseVisualStyleBackColor = false;
            this.btnReaders.FlatAppearance.BorderSize = 0;
            this.btnReaders.Size = new System.Drawing.Size(90, 36);
            this.btnReaders.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReaders.Name = "btnReaders";
            this.btnReaders.TabIndex = 1;
            this.btnReaders.Click += new System.EventHandler(this.btnReaders_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.BackColor = System.Drawing.Color.FromArgb(45, 79, 168);
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategories.Text = "Thể loại";
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.Size = new System.Drawing.Size(90, 36);
            this.btnCategories.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.TabIndex = 2;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnStats
            // 
            this.btnStats.BackColor = System.Drawing.Color.FromArgb(45, 79, 168);
            this.btnStats.ForeColor = System.Drawing.Color.White;
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnStats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStats.Text = "Thống kê";
            this.btnStats.UseVisualStyleBackColor = false;
            this.btnStats.FlatAppearance.BorderSize = 0;
            this.btnStats.Size = new System.Drawing.Size(95, 36);
            this.btnStats.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnStats.Name = "btnStats";
            this.btnStats.TabIndex = 3;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(45, 79, 168);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.Text = "Xuất JSON";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.Size = new System.Drawing.Size(100, 36);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 4;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnImport
            // 
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(45, 79, 168);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImport.Text = "Nhập JSON";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.Size = new System.Drawing.Size(100, 36);
            this.btnImport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnImport.Name = "btnImport";
            this.btnImport.TabIndex = 5;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Size = new System.Drawing.Size(100, 36);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(1240, 740);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thư viện";
            this.MinimumSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.tblBody);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlTop);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.flowTop.ResumeLayout(false);
            this.flowTop.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCover)).EndInit();
            this.flowCoverBtns.ResumeLayout(false);
            this.tblCover.ResumeLayout(false);
            this.tblButtons.ResumeLayout(false);
            this.tblButtons.PerformLayout();
            this.barForm.ResumeLayout(false);
            this.barForm.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlCountBar.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.pnlCenter.PerformLayout();
            this.barFilter.ResumeLayout(false);
            this.barFilter.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tblBody.ResumeLayout(false);
            this.tblBody.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblBody;
        private System.Windows.Forms.TableLayoutPanel pnlFilter;
        private System.Windows.Forms.Label lblFilterTitle;
        private System.Windows.Forms.Panel barFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblFilterCat;
        private System.Windows.Forms.ListBox lstFilter;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.ComboBox cboSort;
        private System.Windows.Forms.Panel pnlCenter;
        private LibraryApp.BufferedFlowPanel flowBooks;
        private System.Windows.Forms.Panel pnlCountBar;
        private System.Windows.Forms.Label lblCrumb;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TableLayoutPanel pnlForm;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Panel barForm;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblBookAuthor;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label lblBookCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblBookQty;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblBookDesc;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblBookCover;
        private System.Windows.Forms.TableLayoutPanel tblCover;
        private System.Windows.Forms.PictureBox picCover;
        private System.Windows.Forms.FlowLayoutPanel flowCoverBtns;
        private System.Windows.Forms.Button btnPickCover;
        private System.Windows.Forms.Button btnRemoveCover;
        private System.Windows.Forms.TableLayoutPanel tblButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progress;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flowTop;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Button btnReaders;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnLogout;
    }
}
