using Figurine_Shop.Forms;
using Figurine_Shop.Models;
using Figurine_Shop.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Figurine_Shop
{
    public partial class AdminForm : Form
    {
        
        private List<Review> _allReviews = new List<Review>();

        public AdminForm()
        {
            InitializeComponent();
        }

        
        private void AdminForm_Load(object sender, EventArgs e)
        {
            
            cmbFilterRating.Items.Clear();
            cmbFilterRating.Items.Add("Все");
            for (int i = 1; i <= 5; i++)
                cmbFilterRating.Items.Add(i.ToString());
            cmbFilterRating.SelectedIndex = 0;

            
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("Все");
            cmbFilterCategory.Items.AddRange(Settings.Categories);
            cmbFilterCategory.SelectedIndex = 0;

            
            LoadData();
        }

        
        private void LoadData()
        {
            _allReviews = ReviewStorage.Load();
            ApplyFilter();
            UpdateStatistics();
        }

        
        private void ApplyFilter()
        {
            
            int? ratingFilter = null;
            if (cmbFilterRating.SelectedIndex > 0)
                ratingFilter = int.Parse(cmbFilterRating.SelectedItem.ToString());

            
            string categoryFilter =
                cmbFilterCategory.SelectedIndex > 0
                    ? cmbFilterCategory.SelectedItem.ToString()
                    : null;

            
            string figureFilter = txtFilterFigure.Text;

            
            var filtered = ReviewAnalyzer.Filter(
                _allReviews, ratingFilter, categoryFilter, figureFilter);

            
            dgvReviews.DataSource = null;
            dgvReviews.DataSource = filtered;

            
            ConfigureColumns();

            
            var critical = ReviewAnalyzer.GetCriticalReviews(filtered);
            dgvCritical.DataSource = null;
            dgvCritical.DataSource = critical;
            ConfigureCriticalColumns();
        }

        
        private void ConfigureColumns()
        {
            if (dgvReviews.Columns.Count == 0) return;

            dgvReviews.Columns["Id"].HeaderText = "№";
            dgvReviews.Columns["UserName"].HeaderText = "Имя";
            dgvReviews.Columns["FigureName"].HeaderText = "Фигурка";
            dgvReviews.Columns["Category"].HeaderText = "Категория";
            dgvReviews.Columns["Rating"].HeaderText = "Оценка";
            dgvReviews.Columns["Comment"].HeaderText = "Отзыв";
            dgvReviews.Columns["Date"].HeaderText = "Дата";
            dgvReviews.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }

        private void ConfigureCriticalColumns()
        {
            if (dgvCritical.Columns.Count == 0) return;

            dgvCritical.Columns["Id"].HeaderText = "№";
            dgvCritical.Columns["UserName"].HeaderText = "Имя";
            dgvCritical.Columns["FigureName"].HeaderText = "Фигурка";
            dgvCritical.Columns["Category"].HeaderText = "Категория";
            dgvCritical.Columns["Rating"].HeaderText = "Оценка";
            dgvCritical.Columns["Comment"].HeaderText = "Отзыв";
            dgvCritical.Columns["Date"].HeaderText = "Дата";
            dgvCritical.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }

        
        private void UpdateStatistics()
        {
            
            double overall = ReviewAnalyzer.CalculateAverage(_allReviews);
            lblOverall.Text = $"Средняя оценка: {overall:F2}";

            
            var lines = new List<string>();
            foreach (var cat in Settings.Categories)
            {
                double avg = ReviewAnalyzer.CalculateAverageByCategory(_allReviews, cat);
                lines.Add($"{cat}: {avg:F2}");
            }
            lblByCategory.Text = string.Join(Environment.NewLine, lines);

            
            lblCount.Text = $"Всего отзывов: {_allReviews.Count}";
        }

        

        

        private void btnBack_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }
    }
}