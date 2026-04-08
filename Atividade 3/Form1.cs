using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            private void Form1_Load(object sender, EventArgs e)
            {
                lblDiaSemana.ResetText();
            }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDia.Text, out int dia))
            {
                lblDiaSemana.Text = "Entrada inválida";
                txtDia.Focus();
                txtDia.SelectAll();
                return;
            }

            switch (dia)
            {
                case 1: lblDiaSemana.Text = "Domingo"; break;
                case 2: lblDiaSemana.Text = "Segunda-feira"; break;
                case 3: lblDiaSemana.Text = "Terça-feira"; break;
                case 4: lblDiaSemana.Text = "Quarta-feira"; break;
                case 5: lblDiaSemana.Text = "Quinta-feira"; break;
                case 6: lblDiaSemana.Text = "Sexta-feira"; break;
                case 7: lblDiaSemana.Text = "Sábado"; break;
                default: lblDiaSemana.Text = "Dia inválido"; break;
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
            // ou Application.Exit();
        }
    }
    }
    }
    }
}


