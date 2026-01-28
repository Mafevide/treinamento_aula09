using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Principal;

namespace treinamento_aula09
{
    public partial class Frm_Cadastramento : Form
    {
        public Frm_Cadastramento()
        {
            InitializeComponent();
        }

        #region FECHAR FORM
        private void Frm_Cadastramento_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(MessageBox.Show("Deseja sair do programa?","Encerrando o programa", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
        #endregion
        #region BOTÃO CADASTRAR
        private void Btn_Cadastro_Click(object sender, EventArgs e)
        {
            if(Tbx_Semestre.Text.Length > 0 && Tbx_RA.Text.Length > 0 && Tbx_Nome.Text.Length > 0
                && Tbx_Disciplina.Text.Length > 0 && Tbx_1Bim.Text.Length > 0 && Tbx_2Bim.Text.Length > 0 
                && Tbx_3Bim.Text.Length > 0 && Tbx_4Bim.Text.Length > 0) {

                DgvCadastro.Enabled = true;
                DataRow novalinha = DtsCadastro.Tables["Agenda"].NewRow();
                novalinha["Disciplina"] = Tbx_Disciplina.Text.ToString();
                novalinha["Semestre"] = Tbx_Semestre.Text.ToString();
                novalinha["RA"] = Tbx_RA.Text;
                novalinha["Nome"] = Tbx_Nome.Text.ToString();
                novalinha["1 Bimestre"] = Tbx_1Bim.Text.ToString();
                novalinha["2 Bimestre"] = Tbx_2Bim.Text.ToString();
                novalinha["3 Bimestre"] = Tbx_3Bim.Text.ToString();
                novalinha["4 Bimestre"] = Tbx_4Bim.Text.ToString();

                double nota1 = Convert.ToDouble(Tbx_1Bim.Text);
                double nota2 = Convert.ToDouble(Tbx_2Bim.Text);
                double nota3 = Convert.ToDouble(Tbx_3Bim.Text);
                double nota4 = Convert.ToDouble(Tbx_4Bim.Text);

                double media = (nota1 + nota2 + nota3 + nota4)/4;
                novalinha["Media"] = Convert.ToString(media);

                if(media >= 5)
                {
                    novalinha["Conceito"] = "APROVADO";
                }
                else if(media < 5)
                {
                    novalinha["Conceito"] = "REPROVADO";
                }
                DtsCadastro.Tables[0].Rows.Add(novalinha);
                DgvCadastro.Enabled = false;

                Tbx_1Bim.Clear();
                Tbx_2Bim.Clear();
                Tbx_3Bim.Clear();
                Tbx_4Bim.Clear();
                Tbx_Disciplina.Clear();
                Tbx_Nome.Clear();
                Tbx_RA.Clear();
                Tbx_Semestre.Clear();
                Tbx_Disciplina.Focus();

            }
            else
            {
                MessageBox.Show("Todos os campos devem estar preenchidos", "Erro", 
                    MessageBoxButtons.OK);
            }
        }
        #endregion
        #region FILTRAGEM
        private void Tbx_Filtro_TextChanged(object sender, EventArgs e)
        {
            switch (Cbx_Procurar.Text)
            {
                case "Semestre":
                    BscAgenda.Filter = "Semestre like '%" + Tbx_Filtro.Text + "%'";
                    break;
                case "RA":
                    BscAgenda.Filter = "RA like '%" + Tbx_Filtro.Text + "%'";
                    break;
                case "Nome":
                    BscAgenda.Filter = "Nome like '%" + Tbx_Filtro.Text + "%'";
                    break;
                case "Conceito":
                    BscAgenda.Filter = "Conceito like '%" + Tbx_Filtro.Text + "%'";
                    break;
                default:
                    Tbx_Filtro.Clear();
                    break;
            }
        }
        #endregion
        #region MENU STRIP - SALVAR DOCUMENTO .TXT (POR LINHA)
        private void porLinhaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Arquivo de texto | *.txt";
            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamWriter SW = new StreamWriter(saveFileDialog1.FileName);
                for(int i = 0; i < DtsCadastro.Tables["Agenda"].Rows.Count; i++)
                {
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["Disciplina"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["Semestre"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["RA"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["Nome"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["1 Bimestre"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["2 Bimestre"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["3 Bimestre"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["4 Bimestre"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["Media"]);
                    SW.WriteLine(DtsCadastro.Tables["Agenda"].Rows[i]["Conceito"]);
                    SW.WriteLine(string.Empty);
                }
                SW.Dispose();
            }
        }
        #endregion
        #region MENU STRIP - SALVAR DOCUMENTO .TXT POR COLUNA
        private void porColunaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Arquivo de texto | *txt";
            if(saveFileDialog1.ShowDialog() == DialogResult.Yes)
            {
                StreamWriter SW = new StreamWriter(saveFileDialog1.FileName);
                for(int i = 0; i < DtsCadastro.Tables["Agenda"].Rows.Count; i++)
                {
                    string Disciplina = DgvCadastro.Rows[i].Cells[0].Value.ToString();
                    string Semestre = DgvCadastro.Rows[i].Cells[1].Value.ToString();
                    string RA = DgvCadastro.Rows[i].Cells[2].Value.ToString();
                    string Nome = DgvCadastro.Rows[i].Cells[3].Value.ToString();
                    string Nota1 = DgvCadastro.Rows[i].Cells[4].Value.ToString();
                    string Nota2 = DgvCadastro.Rows[i].Cells[5].Value.ToString();
                    string Nota3 = DgvCadastro.Rows[i].Cells[6].Value.ToString();
                    string Nota4 = DgvCadastro.Rows[i].Cells[7].Value.ToString();
                    string Media = DgvCadastro.Rows[i].Cells[8].Value.ToString();
                    string Conceito = DgvCadastro.Rows[i].Cells[9].Value.ToString();
                    SW.WriteLine(Disciplina + " | " + Semestre + " | " + RA + " | " + Nome + " | " +
                        Nota1 + " | " + Nota2 + " | " + Nota3 + " | " + Nota4 + " | " +
                        Media + " | " + Conceito + " | " );
                }
                SW.Dispose();
            }
        }
        #endregion
    }
}
