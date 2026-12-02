#nullable disable
namespace LibraryApp
{
    partial class StatsForm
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
            System.Windows.Forms.DataGridViewCellStyle sty_gridOverdue_hdr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridOverdue_cell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_colDue = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridMonth_hdr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle sty_gridMonth_cell = new System.Windows.Forms.DataGridViewCellStyle();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.tblCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlOnLoan = new System.Windows.Forms.Panel();
            this.lblOnLoan = new System.Windows.Forms.Label();
            this.lblOnLoanCaption = new System.Windows.Forms.Label();
            this.pnlOverdue = new System.Windows.Forms.Panel();
            this.lblOverdue = new System.Windows.Forms.Label();
            this.lblOverdueCaption = new System.Windows.Forms.Label();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tblLower = new System.Windows.Forms.TableLayoutPanel();
            this.lblOverdueTitle = new System.Windows.Forms.Label();
            this.lblMonthTitle = new System.Windows.Forms.Label();
            this.gridOverdue = new System.Windows.Forms.DataGridView();
            this.colTicket = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReader = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBooks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridMonth = new System.Windows.Forms.DataGridView();
            this.colMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTickets = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridOverdue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonth)).BeginInit();
            this.tblMain.SuspendLayout();
            this.tblCards.SuspendLayout();
            this.pnlOnLoan.SuspendLayout();
            this.pnlOverdue.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            this.tblLower.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMain
            // 
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Padding = new System.Windows.Forms.Padding(20);
            this.tblMain.ColumnCount = 1;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.RowCount = 2;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100));
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.Name = "tblMain";
            this.tblMain.TabIndex = 0;
            this.tblMain.Controls.Add(this.tblCards, 0, 0);
            this.tblMain.Controls.Add(this.tblLower, 0, 1);
            // 
            // tblCards
            // 
            this.tblCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCards.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.tblCards.ColumnCount = 4;
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.RowCount = 1;
            this.tblCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCards.Name = "tblCards";
            this.tblCards.TabIndex = 0;
            this.tblCards.Controls.Add(this.pnlOnLoan, 0, 0);
            this.tblCards.Controls.Add(this.pnlOverdue, 1, 0);
            this.tblCards.Controls.Add(this.pnlTotal, 2, 0);
            this.tblCards.Controls.Add(this.btnRefresh, 3, 0);
            // 
            // pnlOnLoan
            // 
            this.pnlOnLoan.BackColor = System.Drawing.Color.White;
            this.pnlOnLoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOnLoan.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlOnLoan.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlOnLoan.Name = "pnlOnLoan";
            this.pnlOnLoan.TabIndex = 0;
            this.pnlOnLoan.Controls.Add(this.lblOnLoan);
            this.pnlOnLoan.Controls.Add(this.lblOnLoanCaption);
            // 
            // lblOnLoan
            // 
            this.lblOnLoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOnLoan.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOnLoan.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblOnLoan.Text = "0";
            this.lblOnLoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOnLoan.Name = "lblOnLoan";
            this.lblOnLoan.TabIndex = 0;
            // 
            // lblOnLoanCaption
            // 
            this.lblOnLoanCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOnLoanCaption.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblOnLoanCaption.Size = new System.Drawing.Size(100, 24);
            this.lblOnLoanCaption.Text = "Sách đang mượn";
            this.lblOnLoanCaption.Name = "lblOnLoanCaption";
            this.lblOnLoanCaption.TabIndex = 1;
            // 
            // pnlOverdue
            // 
            this.pnlOverdue.BackColor = System.Drawing.Color.White;
            this.pnlOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverdue.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlOverdue.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlOverdue.Name = "pnlOverdue";
            this.pnlOverdue.TabIndex = 1;
            this.pnlOverdue.Controls.Add(this.lblOverdue);
            this.pnlOverdue.Controls.Add(this.lblOverdueCaption);
            // 
            // lblOverdue
            // 
            this.lblOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOverdue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOverdue.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblOverdue.Text = "0";
            this.lblOverdue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOverdue.Name = "lblOverdue";
            this.lblOverdue.TabIndex = 0;
            // 
            // lblOverdueCaption
            // 
            this.lblOverdueCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverdueCaption.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblOverdueCaption.Size = new System.Drawing.Size(100, 24);
            this.lblOverdueCaption.Text = "Phiếu quá hạn";
            this.lblOverdueCaption.Name = "lblOverdueCaption";
            this.lblOverdueCaption.TabIndex = 1;
            // 
            // pnlTotal
            // 
            this.pnlTotal.BackColor = System.Drawing.Color.White;
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlTotal.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.TabIndex = 2;
            this.pnlTotal.Controls.Add(this.lblTotal);
            this.pnlTotal.Controls.Add(this.lblTotalCaption);
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblTotal.Text = "0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 0;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTotalCaption.Size = new System.Drawing.Size(100, 24);
            this.lblTotalCaption.Text = "Tổng số phiếu";
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(242, 140, 40);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // tblLower
            // 
            this.tblLower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblLower.Margin = new System.Windows.Forms.Padding(0);
            this.tblLower.ColumnCount = 2;
            this.tblLower.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLower.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 320));
            this.tblLower.RowCount = 2;
            this.tblLower.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28));
            this.tblLower.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLower.Name = "tblLower";
            this.tblLower.TabIndex = 1;
            this.tblLower.Controls.Add(this.lblOverdueTitle, 0, 0);
            this.tblLower.Controls.Add(this.lblMonthTitle, 1, 0);
            this.tblLower.Controls.Add(this.gridOverdue, 0, 1);
            this.tblLower.Controls.Add(this.gridMonth, 1, 1);
            // 
            // lblOverdueTitle
            // 
            this.lblOverdueTitle.AutoSize = true;
            this.lblOverdueTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOverdueTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblOverdueTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblOverdueTitle.Text = "Phiếu quá hạn";
            this.lblOverdueTitle.Name = "lblOverdueTitle";
            this.lblOverdueTitle.TabIndex = 0;
            // 
            // lblMonthTitle
            // 
            this.lblMonthTitle.AutoSize = true;
            this.lblMonthTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMonthTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMonthTitle.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            this.lblMonthTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblMonthTitle.Text = "Lượt mượn theo tháng";
            this.lblMonthTitle.Name = "lblMonthTitle";
            this.lblMonthTitle.TabIndex = 1;
            // 
            // gridOverdue
            // 
            sty_gridOverdue_hdr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_gridOverdue_hdr.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridOverdue_hdr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            sty_gridOverdue_hdr.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridOverdue_hdr.SelectionBackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridOverdue_hdr.SelectionForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridOverdue_hdr.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            sty_gridOverdue_cell.BackColor = System.Drawing.Color.White;
            sty_gridOverdue_cell.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_gridOverdue_cell.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_gridOverdue_cell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 247);
            sty_gridOverdue_cell.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_colDue.Format = "dd/MM/yyyy";
            this.gridOverdue.AllowUserToAddRows = false;
            this.gridOverdue.AllowUserToDeleteRows = false;
            this.gridOverdue.AllowUserToResizeRows = false;
            this.gridOverdue.AutoGenerateColumns = false;
            this.gridOverdue.BackgroundColor = System.Drawing.Color.White;
            this.gridOverdue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridOverdue.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridOverdue.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridOverdue.ColumnHeadersDefaultCellStyle = sty_gridOverdue_hdr;
            this.gridOverdue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridOverdue.ColumnHeadersHeight = 34;
            this.gridOverdue.DefaultCellStyle = sty_gridOverdue_cell;
            this.gridOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOverdue.EnableHeadersVisualStyles = false;
            this.gridOverdue.GridColor = System.Drawing.Color.FromArgb(227, 231, 239);
            this.gridOverdue.MultiSelect = false;
            this.gridOverdue.ReadOnly = true;
            this.gridOverdue.RowHeadersVisible = false;
            this.gridOverdue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOverdue.RowTemplate.Height = 28;
            this.gridOverdue.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.gridOverdue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTicket, this.colReader, this.colDue, this.colLate, this.colBooks });
            this.gridOverdue.Name = "gridOverdue";
            this.gridOverdue.TabIndex = 2;
            // 
            // colTicket
            // 
            this.colTicket.DataPropertyName = "TicketId";
            this.colTicket.HeaderText = "Phiếu";
            this.colTicket.ReadOnly = true;
            this.colTicket.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTicket.Width = 60;
            this.colTicket.Name = "colTicket";
            // 
            // colReader
            // 
            this.colReader.DataPropertyName = "Reader";
            this.colReader.HeaderText = "Độc giả";
            this.colReader.ReadOnly = true;
            this.colReader.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colReader.Width = 140;
            this.colReader.Name = "colReader";
            // 
            // colDue
            // 
            this.colDue.DataPropertyName = "DueDate";
            this.colDue.HeaderText = "Hạn trả";
            this.colDue.ReadOnly = true;
            this.colDue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDue.Width = 95;
            this.colDue.DefaultCellStyle = sty_colDue;
            this.colDue.Name = "colDue";
            // 
            // colLate
            // 
            this.colLate.DataPropertyName = "DaysLate";
            this.colLate.HeaderText = "Trễ (ngày)";
            this.colLate.ReadOnly = true;
            this.colLate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colLate.Width = 90;
            this.colLate.Name = "colLate";
            // 
            // colBooks
            // 
            this.colBooks.DataPropertyName = "Books";
            this.colBooks.HeaderText = "Sách chưa trả";
            this.colBooks.ReadOnly = true;
            this.colBooks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBooks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colBooks.FillWeight = 100F;
            this.colBooks.MinimumWidth = 80;
            this.colBooks.Name = "colBooks";
            // 
            // gridMonth
            // 
            sty_gridMonth_hdr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            sty_gridMonth_hdr.BackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridMonth_hdr.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            sty_gridMonth_hdr.ForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridMonth_hdr.SelectionBackColor = System.Drawing.Color.FromArgb(232, 237, 248);
            sty_gridMonth_hdr.SelectionForeColor = System.Drawing.Color.FromArgb(31, 60, 136);
            sty_gridMonth_hdr.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            sty_gridMonth_cell.BackColor = System.Drawing.Color.White;
            sty_gridMonth_cell.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            sty_gridMonth_cell.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            sty_gridMonth_cell.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 247);
            sty_gridMonth_cell.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.gridMonth.AllowUserToAddRows = false;
            this.gridMonth.AllowUserToDeleteRows = false;
            this.gridMonth.AllowUserToResizeRows = false;
            this.gridMonth.AutoGenerateColumns = false;
            this.gridMonth.BackgroundColor = System.Drawing.Color.White;
            this.gridMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridMonth.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridMonth.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridMonth.ColumnHeadersDefaultCellStyle = sty_gridMonth_hdr;
            this.gridMonth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridMonth.ColumnHeadersHeight = 34;
            this.gridMonth.DefaultCellStyle = sty_gridMonth_cell;
            this.gridMonth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMonth.EnableHeadersVisualStyles = false;
            this.gridMonth.GridColor = System.Drawing.Color.FromArgb(227, 231, 239);
            this.gridMonth.MultiSelect = false;
            this.gridMonth.ReadOnly = true;
            this.gridMonth.RowHeadersVisible = false;
            this.gridMonth.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMonth.RowTemplate.Height = 28;
            this.gridMonth.Margin = new System.Windows.Forms.Padding(0);
            this.gridMonth.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMonth, this.colTickets, this.colBookCount });
            this.gridMonth.Name = "gridMonth";
            this.gridMonth.TabIndex = 3;
            // 
            // colMonth
            // 
            this.colMonth.DataPropertyName = "Month";
            this.colMonth.HeaderText = "Tháng";
            this.colMonth.ReadOnly = true;
            this.colMonth.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMonth.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMonth.FillWeight = 100F;
            this.colMonth.MinimumWidth = 80;
            this.colMonth.Name = "colMonth";
            // 
            // colTickets
            // 
            this.colTickets.DataPropertyName = "Tickets";
            this.colTickets.HeaderText = "Số phiếu";
            this.colTickets.ReadOnly = true;
            this.colTickets.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTickets.Width = 80;
            this.colTickets.Name = "colTickets";
            // 
            // colBookCount
            // 
            this.colBookCount.DataPropertyName = "Books";
            this.colBookCount.HeaderText = "Số cuốn";
            this.colBookCount.ReadOnly = true;
            this.colBookCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBookCount.Width = 80;
            this.colBookCount.Name = "colBookCount";
            // 
            // StatsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thống kê";
            this.MinimumSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.tblMain);
            this.Name = "StatsForm";
            this.Load += new System.EventHandler(this.StatsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOverdue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonth)).EndInit();
            this.tblLower.ResumeLayout(false);
            this.tblLower.PerformLayout();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.pnlOverdue.ResumeLayout(false);
            this.pnlOverdue.PerformLayout();
            this.pnlOnLoan.ResumeLayout(false);
            this.pnlOnLoan.PerformLayout();
            this.tblCards.ResumeLayout(false);
            this.tblCards.PerformLayout();
            this.tblMain.ResumeLayout(false);
            this.tblMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.TableLayoutPanel tblCards;
        private System.Windows.Forms.Panel pnlOnLoan;
        private System.Windows.Forms.Label lblOnLoan;
        private System.Windows.Forms.Label lblOnLoanCaption;
        private System.Windows.Forms.Panel pnlOverdue;
        private System.Windows.Forms.Label lblOverdue;
        private System.Windows.Forms.Label lblOverdueCaption;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tblLower;
        private System.Windows.Forms.Label lblOverdueTitle;
        private System.Windows.Forms.Label lblMonthTitle;
        private System.Windows.Forms.DataGridView gridOverdue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicket;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReader;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBooks;
        private System.Windows.Forms.DataGridView gridMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookCount;
    }
}
