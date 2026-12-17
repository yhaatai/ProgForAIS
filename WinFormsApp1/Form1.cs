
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
    public partial class Form1 : Form
    {
        private ILogic logic;
        public Form1()
        {
            InitializeComponent();

            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            logic = ninjectKernel.Get<ILogic>();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textId.Text, out id))
            {
                MessageBox.Show("ВВЕДИ ID");
            }
            logic.RemoveSims(id);
            textName.Clear();
            textAge.Clear();
            textSex.Clear();
            textId.Clear();

            dataGridView1.DataSource = logic.GetSims();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textName.Text;
            int age;
            if (!int.TryParse(textAge.Text, out age))
            {
                MessageBox.Show("ВВЕДИ ЧИСЛО");
            }

            string sex = textSex.Text;
            logic.AddSims(name, age, sex);
            textName.Clear();
            textAge.Clear();
            textSex.Clear();
            textId.Clear();

            dataGridView1.DataSource = logic.GetSims();
        }
        private void buttonShow_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = logic.GetSims();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textId.Text, out id))
            {
                MessageBox.Show("ВВЕДИ ID");
                return;
            }
            String Nname = textName.Text;
            int Nage;
            if (string.IsNullOrEmpty(Nname))
            {
                MessageBox.Show("ВВЕДИ ИМЯ");
            }
            String Nsex = textSex.Text;
            if (!int.TryParse(textAge.Text, out Nage))
            {
                MessageBox.Show("ВВЕДИ ЧИСЛО");
            }
            logic.UpdateSim(id, Nname, Nage, Nsex);
            textName.Clear();
            textAge.Clear();
            textSex.Clear();
            textId.Clear();

            dataGridView1.DataSource = logic.GetSims();
        }

        private void buttonGetsex_Click(object sender, EventArgs e)
        {
            String sex = textSex.Text;
            dataGridView1.DataSource = logic.GetSex(sex);
        }

        private void buttonGetAdult_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = logic.GetAdult();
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
