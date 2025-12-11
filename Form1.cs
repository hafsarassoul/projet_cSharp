using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace premier_projet_WinForm
{
    public partial class Form1 : Form
    {
        List<Personne> list_personnes = new List<Personne>();
        private object txtPrenom;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cb.SelectedIndex = 0;
            this.load_table();

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.vider();

        }
        private void vider()
        {
            tb1.Text = string.Empty;
            tb2.Text = string.Empty;    
            tb3.Text = "";
            rb1.Checked = false;
            rb2.Checked = false;
            cb1.Checked = false;
            cb2.Checked = false;
            cb3.Checked = false;
            cb4.Checked = false;
            cb.SelectedIndex = 0;
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Personne p = new Personne();
            p.Prenom = tb1.Text;
            p.Nom = tb2.Text;
            p.Age = int.Parse(tb3.Text);
            p.Sexe = (rb2.Checked == true) ? "Femme" : "Homme";
            string tmp = "";
            if(cb1.Checked)
            {
                tmp += " FR";
            }
            if (cb2.Checked)
            {
                tmp += " ANG";
            }
            if (cb3.Checked)
            {
                tmp += " ESP";
            }
            if (cb4.Checked)
            {
                tmp += " AR";
            }
            p.Langue = tmp;
            p.Classe = cb.Text;

            p.Id = list_personnes.Count+1;
            list_personnes.Add(p);
            MessageBox.Show("Personne Ajoute","Enregistrement",MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.vider();
            this.load_table();


        }
        private void load_table()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = list_personnes;
        }

        private void cb1_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("test");
        }
    }
  

    }
