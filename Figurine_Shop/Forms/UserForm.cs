using Figurine_Shop.Models;
using Figurine_Shop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Figurine_Shop.Forms
{
    public partial class UserForm : Form
    {
        private bool _closingProgrammatically = false;
        public UserForm()
        {
            InitializeComponent();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(Settings.Categories);

            
            cmbCategory.SelectedIndex = 0;

            
            txtDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblError.Text = "Введите имя";
                txtName.Focus();
                return;
            }

            if (!txtName.Text.Any(char.IsLetter))
            {
                lblError.Text = "Имя должно буквы";
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFigure.Text))
            {
                lblError.Text = "Введите название фигурки";
                txtFigure.Focus();
                return;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                lblError.Text = "Выберите категорию";
                cmbCategory.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                lblError.Text = "Введите текст отзыва";
                txtComment.Focus();
                return;
            }

            int rating = (int)numRating.Value;
            if (rating < 1 || rating > 5)
            {
                lblError.Text = "Оценка должна быть от 1 до 5";
                return;
            }

            var reviews = ReviewStorage.Load();

            int newId = reviews.Count > 0 ? reviews[reviews.Count - 1].Id + 1 : 1;

            var review = new Review
            {
                Id = newId,
                UserName = txtName.Text.Trim(),
                FigureName = txtFigure.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString(),
                Rating = rating,
                Comment = txtComment.Text.Trim(),
                Date = DateTime.Now
            };

            reviews.Add(review);
            ReviewStorage.Save(reviews);

            
            MessageBox.Show("Спасибо! Ваш отзыв сохранён.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtFigure.Clear();
            txtComment.Clear();
            numRating.Value = 5;
            cmbCategory.SelectedIndex = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _closingProgrammatically = true;

            var loginForm = new LoginForm();
            loginForm.Show();

            
            this.Close();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void UserForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_closingProgrammatically)
                Application.Exit();
        }
    }
}
