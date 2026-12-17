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
        private bool _closingProgrammatically = false;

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

            
            ConfigureColumns(dgvReviews);

            
            var critical = ReviewAnalyzer.GetCriticalReviews(filtered);
            dgvCritical.DataSource = null;
            dgvCritical.DataSource = critical;
            ConfigureColumns(dgvCritical);
        }


        private void ConfigureColumns(DataGridView grid)
        {
            if (grid.Columns.Count == 0) return;

            grid.Columns["Id"].HeaderText = "№";
            grid.Columns["UserName"].HeaderText = "Имя";
            grid.Columns["FigureName"].HeaderText = "Фигурка";
            grid.Columns["Category"].HeaderText = "Категория";
            grid.Columns["Rating"].HeaderText = "Оценка";
            grid.Columns["Comment"].HeaderText = "Отзыв";
            grid.Columns["Date"].HeaderText = "Дата";
            grid.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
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
            _closingProgrammatically = true;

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

        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_closingProgrammatically)
                Application.Exit();
        }
    }
}