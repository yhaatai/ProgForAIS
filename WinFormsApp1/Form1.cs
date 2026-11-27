
using Core;
using System;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Logic logic = new Logic();
        public Form1()
        {
            InitializeComponent();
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
        }
        private void buttonShow_Click(object sender, EventArgs e)
        {
            listSims.Items.Clear();
            foreach (var sim in logic.GetSims())
            {
                listSims.Items.Add(sim.ToString());
            }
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
        }

        private void buttonGetsex_Click(object sender, EventArgs e)
        {
            String sex = textSex.Text;
            listSims.Items.Clear();
            foreach (var sim in logic.GetSex(sex))
            {
                listSims.Items.Add(sim.ToString());
            }
        }

        private void buttonGetAdult_Click(object sender, EventArgs e)
        {
            listSims.Items.Clear();
            foreach (var sim in logic.GetAdult())
            {
                listSims.Items.Add(sim.ToString());
            }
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

        
    }
}
