
using Core;
using DataAccessLayer;
using Ninject;
using Shared;
using System;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form1 : Form, IView
    {
        public Form1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Это все события, которые будет использовать Presenter
        /// Короче просто реализуем интерфейс IView.cs
        /// </summary>
        public event EventHandler AddClicked;
        public event EventHandler DeleteClicked;
        public event EventHandler ShowClicked;
        public event EventHandler UpdateClicked;
        public event EventHandler GetSexClicked;
        public event EventHandler GetAdultClicked;

        public string SimName { get { return textName.Text; } }
        public string AgeText { get { return textAge.Text; } }
        public string Sex { get { return textSex.Text; } }
        public string IdText { get { return textId.Text; } }

        public void SetSims(IEnumerable<SimDto> sims)
        {
            dataGridView1.DataSource = sims;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }








        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            DeleteClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            ShowClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            UpdateClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonGetsex_Click(object sender, EventArgs e)
        {
            GetSexClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonGetAdult_Click(object sender, EventArgs e)
        {
            GetAdultClicked?.Invoke(this, EventArgs.Empty);
        }






        // мусор
        private void textId_TextChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void textSex_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
