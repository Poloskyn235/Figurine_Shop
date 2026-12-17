namespace Figurine_Shop
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.lblFilterRating = new System.Windows.Forms.Label();
            this.cmbFilterRating = new System.Windows.Forms.ComboBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.lblFilterFigure = new System.Windows.Forms.Label();
            this.txtFilterFigure = new System.Windows.Forms.TextBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.lblOverall = new System.Windows.Forms.Label();
            this.lblByCategory = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblCriticalTitle = new System.Windows.Forms.Label();
            this.dgvCritical = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCritical)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(333, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Аналитика отзывов";
            // 
            // dgvReviews
            // 
            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviews.Location = new System.Drawing.Point(12, 61);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersWidth = 62;
            this.dgvReviews.RowTemplate.Height = 28;
            this.dgvReviews.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReviews.Size = new System.Drawing.Size(859, 345);
            this.dgvReviews.TabIndex = 1;
            // 
            // lblFilterRating
            // 
            this.lblFilterRating.AutoSize = true;
            this.lblFilterRating.Location = new System.Drawing.Point(893, 91);
            this.lblFilterRating.Name = "lblFilterRating";
            this.lblFilterRating.Size = new System.Drawing.Size(69, 20);
            this.lblFilterRating.TabIndex = 2;
            this.lblFilterRating.Text = "Оценка:";
            // 
            // cmbFilterRating
            // 
            this.cmbFilterRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterRating.FormattingEnabled = true;
            this.cmbFilterRating.Location = new System.Drawing.Point(1012, 88);
            this.cmbFilterRating.Name = "cmbFilterRating";
            this.cmbFilterRating.Size = new System.Drawing.Size(121, 28);
            this.cmbFilterRating.TabIndex = 3;
            // 
            // lblFilterCategory
            // 
            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Location = new System.Drawing.Point(893, 190);
            this.lblFilterCategory.Name = "lblFilterCategory";
            this.lblFilterCategory.Size = new System.Drawing.Size(93, 20);
            this.lblFilterCategory.TabIndex = 4;
            this.lblFilterCategory.Text = "Категория:";
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Location = new System.Drawing.Point(1012, 182);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(121, 28);
            this.cmbFilterCategory.TabIndex = 5;
            // 
            // lblFilterFigure
            // 
            this.lblFilterFigure.AutoSize = true;
            this.lblFilterFigure.Location = new System.Drawing.Point(893, 273);
            this.lblFilterFigure.Name = "lblFilterFigure";
            this.lblFilterFigure.Size = new System.Drawing.Size(77, 20);
            this.lblFilterFigure.TabIndex = 6;
            this.lblFilterFigure.Text = "Фигурка:";
            // 
            // txtFilterFigure
            // 
            this.txtFilterFigure.Location = new System.Drawing.Point(1012, 267);
            this.txtFilterFigure.Name = "txtFilterFigure";
            this.txtFilterFigure.Size = new System.Drawing.Size(121, 26);
            this.txtFilterFigure.TabIndex = 7;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Location = new System.Drawing.Point(1274, 91);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(147, 55);
            this.btnApplyFilter.TabIndex = 8;
            this.btnApplyFilter.Text = "Применить фильтр";
            this.btnApplyFilter.UseVisualStyleBackColor = true;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1274, 251);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(147, 55);
            this.btnRefresh.TabIndex = 9;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(1274, 168);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(147, 55);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.AutoSize = true;
            this.lblStatsTitle.Location = new System.Drawing.Point(897, 487);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.Size = new System.Drawing.Size(99, 20);
            this.lblStatsTitle.TabIndex = 11;
            this.lblStatsTitle.Text = "Статистика";
            // 
            // lblOverall
            // 
            this.lblOverall.AutoSize = true;
            this.lblOverall.Location = new System.Drawing.Point(897, 530);
            this.lblOverall.Name = "lblOverall";
            this.lblOverall.Size = new System.Drawing.Size(51, 20);
            this.lblOverall.TabIndex = 12;
            this.lblOverall.Text = "label1";
            // 
            // lblByCategory
            // 
            this.lblByCategory.AutoSize = true;
            this.lblByCategory.Location = new System.Drawing.Point(897, 573);
            this.lblByCategory.Name = "lblByCategory";
            this.lblByCategory.Size = new System.Drawing.Size(51, 20);
            this.lblByCategory.TabIndex = 13;
            this.lblByCategory.Text = "label1";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(897, 666);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(51, 20);
            this.lblCount.TabIndex = 14;
            this.lblCount.Text = "label1";
            // 
            // lblCriticalTitle
            // 
            this.lblCriticalTitle.AutoSize = true;
            this.lblCriticalTitle.Location = new System.Drawing.Point(333, 434);
            this.lblCriticalTitle.Name = "lblCriticalTitle";
            this.lblCriticalTitle.Size = new System.Drawing.Size(206, 20);
            this.lblCriticalTitle.TabIndex = 15;
            this.lblCriticalTitle.Text = "Критические отзывы (1–2)";
            // 
            // dgvCritical
            // 
            this.dgvCritical.AllowUserToAddRows = false;
            this.dgvCritical.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCritical.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCritical.Location = new System.Drawing.Point(12, 472);
            this.dgvCritical.Name = "dgvCritical";
            this.dgvCritical.ReadOnly = true;
            this.dgvCritical.RowHeadersWidth = 62;
            this.dgvCritical.RowTemplate.Height = 28;
            this.dgvCritical.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCritical.Size = new System.Drawing.Size(859, 345);
            this.dgvCritical.TabIndex = 16;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 838);
            this.Controls.Add(this.dgvCritical);
            this.Controls.Add(this.lblCriticalTitle);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblByCategory);
            this.Controls.Add(this.lblOverall);
            this.Controls.Add(this.lblStatsTitle);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.txtFilterFigure);
            this.Controls.Add(this.lblFilterFigure);
            this.Controls.Add(this.cmbFilterCategory);
            this.Controls.Add(this.lblFilterCategory);
            this.Controls.Add(this.cmbFilterRating);
            this.Controls.Add(this.lblFilterRating);
            this.Controls.Add(this.dgvReviews);
            this.Controls.Add(this.lblTitle);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Figurine_Shop-поддержка";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminForm_FormClosed);
            this.Load += new System.EventHandler(this.AdminForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCritical)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.Label lblFilterRating;
        private System.Windows.Forms.ComboBox cmbFilterRating;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Label lblFilterFigure;
        private System.Windows.Forms.TextBox txtFilterFigure;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblStatsTitle;
        private System.Windows.Forms.Label lblOverall;
        private System.Windows.Forms.Label lblByCategory;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblCriticalTitle;
        private System.Windows.Forms.DataGridView dgvCritical;
    }
}