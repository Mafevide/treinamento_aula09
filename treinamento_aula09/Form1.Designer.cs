namespace treinamento_aula09
{
    partial class Frm_Cadastramento
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Tbx_1Bim = new System.Windows.Forms.TextBox();
            this.Tbx_2Bim = new System.Windows.Forms.TextBox();
            this.Tbx_3Bim = new System.Windows.Forms.TextBox();
            this.Tbx_4Bim = new System.Windows.Forms.TextBox();
            this.Tbx_Nome = new System.Windows.Forms.TextBox();
            this.Tbx_RA = new System.Windows.Forms.TextBox();
            this.Tbx_Semestre = new System.Windows.Forms.TextBox();
            this.Tbx_Disciplina = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Cbx_Procurar = new System.Windows.Forms.ComboBox();
            this.Tbx_Filtro = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.Btn_Cadastro = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DgvCadastro = new System.Windows.Forms.DataGridView();
            this.disciplinaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.semestreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bimestreDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bimestreDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bimestreDataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bimestreDataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mediaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.conceitoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BscAgenda = new System.Windows.Forms.BindingSource(this.components);
            this.DtsCadastro = new System.Data.DataSet();
            this.DtbAgenda = new System.Data.DataTable();
            this.DtcIndice = new System.Data.DataColumn();
            this.DtcSemestre = new System.Data.DataColumn();
            this.DtcDisciplina = new System.Data.DataColumn();
            this.DtcRA = new System.Data.DataColumn();
            this.DtcNome = new System.Data.DataColumn();
            this.Dtc1Bim = new System.Data.DataColumn();
            this.Dtc2Bim = new System.Data.DataColumn();
            this.Dtc3Bim = new System.Data.DataColumn();
            this.Dtc4Bim = new System.Data.DataColumn();
            this.DtcMedia = new System.Data.DataColumn();
            this.DtcConceito = new System.Data.DataColumn();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.textoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.porLinhaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.porColunaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCadastro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BscAgenda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtsCadastro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtbAgenda)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.Tbx_1Bim);
            this.panel1.Controls.Add(this.Tbx_2Bim);
            this.panel1.Controls.Add(this.Tbx_3Bim);
            this.panel1.Controls.Add(this.Tbx_4Bim);
            this.panel1.Controls.Add(this.Tbx_Nome);
            this.panel1.Controls.Add(this.Tbx_RA);
            this.panel1.Controls.Add(this.Tbx_Semestre);
            this.panel1.Controls.Add(this.Tbx_Disciplina);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 39);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(479, 251);
            this.panel1.TabIndex = 0;
            // 
            // Tbx_1Bim
            // 
            this.Tbx_1Bim.Location = new System.Drawing.Point(335, 19);
            this.Tbx_1Bim.Name = "Tbx_1Bim";
            this.Tbx_1Bim.Size = new System.Drawing.Size(128, 20);
            this.Tbx_1Bim.TabIndex = 19;
            // 
            // Tbx_2Bim
            // 
            this.Tbx_2Bim.Location = new System.Drawing.Point(335, 83);
            this.Tbx_2Bim.Name = "Tbx_2Bim";
            this.Tbx_2Bim.Size = new System.Drawing.Size(128, 20);
            this.Tbx_2Bim.TabIndex = 18;
            // 
            // Tbx_3Bim
            // 
            this.Tbx_3Bim.Location = new System.Drawing.Point(335, 150);
            this.Tbx_3Bim.Name = "Tbx_3Bim";
            this.Tbx_3Bim.Size = new System.Drawing.Size(128, 20);
            this.Tbx_3Bim.TabIndex = 17;
            // 
            // Tbx_4Bim
            // 
            this.Tbx_4Bim.Location = new System.Drawing.Point(335, 212);
            this.Tbx_4Bim.Name = "Tbx_4Bim";
            this.Tbx_4Bim.Size = new System.Drawing.Size(128, 20);
            this.Tbx_4Bim.TabIndex = 16;
            // 
            // Tbx_Nome
            // 
            this.Tbx_Nome.Location = new System.Drawing.Point(110, 212);
            this.Tbx_Nome.Name = "Tbx_Nome";
            this.Tbx_Nome.Size = new System.Drawing.Size(128, 20);
            this.Tbx_Nome.TabIndex = 15;
            // 
            // Tbx_RA
            // 
            this.Tbx_RA.Location = new System.Drawing.Point(110, 150);
            this.Tbx_RA.Name = "Tbx_RA";
            this.Tbx_RA.Size = new System.Drawing.Size(128, 20);
            this.Tbx_RA.TabIndex = 14;
            // 
            // Tbx_Semestre
            // 
            this.Tbx_Semestre.Location = new System.Drawing.Point(110, 83);
            this.Tbx_Semestre.Name = "Tbx_Semestre";
            this.Tbx_Semestre.Size = new System.Drawing.Size(128, 20);
            this.Tbx_Semestre.TabIndex = 13;
            // 
            // Tbx_Disciplina
            // 
            this.Tbx_Disciplina.Location = new System.Drawing.Point(110, 19);
            this.Tbx_Disciplina.Name = "Tbx_Disciplina";
            this.Tbx_Disciplina.Size = new System.Drawing.Size(128, 20);
            this.Tbx_Disciplina.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(257, 218);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 14);
            this.label5.TabIndex = 7;
            this.label5.Text = "4º Bim:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(257, 156);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 14);
            this.label6.TabIndex = 6;
            this.label6.Text = "3º Bim:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(257, 89);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 14);
            this.label7.TabIndex = 5;
            this.label7.Text = "2º Bim:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(257, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 14);
            this.label8.TabIndex = 4;
            this.label8.Text = "1º Bim:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(18, 218);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 14);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nome:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 14);
            this.label3.TabIndex = 2;
            this.label3.Text = "RA:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Semestre:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Disciplina:";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.Cbx_Procurar);
            this.panel2.Controls.Add(this.Tbx_Filtro);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Location = new System.Drawing.Point(497, 39);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(291, 172);
            this.panel2.TabIndex = 1;
            // 
            // Cbx_Procurar
            // 
            this.Cbx_Procurar.FormattingEnabled = true;
            this.Cbx_Procurar.Items.AddRange(new object[] {
            "Semestre",
            "RA",
            "Conceito",
            "Nome"});
            this.Cbx_Procurar.Location = new System.Drawing.Point(116, 18);
            this.Cbx_Procurar.Name = "Cbx_Procurar";
            this.Cbx_Procurar.Size = new System.Drawing.Size(140, 21);
            this.Cbx_Procurar.TabIndex = 12;
            // 
            // Tbx_Filtro
            // 
            this.Tbx_Filtro.Location = new System.Drawing.Point(116, 110);
            this.Tbx_Filtro.Name = "Tbx_Filtro";
            this.Tbx_Filtro.Size = new System.Drawing.Size(140, 20);
            this.Tbx_Filtro.TabIndex = 11;
            this.Tbx_Filtro.TextChanged += new System.EventHandler(this.Tbx_Filtro_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(33, 116);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 14);
            this.label10.TabIndex = 9;
            this.label10.Text = "Filtro:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(16, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 14);
            this.label9.TabIndex = 8;
            this.label9.Text = "Procurar por: ";
            // 
            // Btn_Cadastro
            // 
            this.Btn_Cadastro.BackColor = System.Drawing.Color.Plum;
            this.Btn_Cadastro.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Cadastro.Location = new System.Drawing.Point(497, 217);
            this.Btn_Cadastro.Name = "Btn_Cadastro";
            this.Btn_Cadastro.Size = new System.Drawing.Size(291, 73);
            this.Btn_Cadastro.TabIndex = 10;
            this.Btn_Cadastro.Text = "CADASTRAR";
            this.Btn_Cadastro.UseVisualStyleBackColor = false;
            this.Btn_Cadastro.Click += new System.EventHandler(this.Btn_Cadastro_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.DgvCadastro);
            this.panel3.Location = new System.Drawing.Point(12, 296);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(776, 235);
            this.panel3.TabIndex = 2;
            // 
            // DgvCadastro
            // 
            this.DgvCadastro.AutoGenerateColumns = false;
            this.DgvCadastro.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvCadastro.BackgroundColor = System.Drawing.SystemColors.Menu;
            this.DgvCadastro.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DgvCadastro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvCadastro.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.disciplinaDataGridViewTextBoxColumn,
            this.semestreDataGridViewTextBoxColumn,
            this.rADataGridViewTextBoxColumn,
            this.nomeDataGridViewTextBoxColumn,
            this.bimestreDataGridViewTextBoxColumn,
            this.bimestreDataGridViewTextBoxColumn1,
            this.bimestreDataGridViewTextBoxColumn2,
            this.bimestreDataGridViewTextBoxColumn3,
            this.mediaDataGridViewTextBoxColumn,
            this.conceitoDataGridViewTextBoxColumn});
            this.DgvCadastro.DataSource = this.BscAgenda;
            this.DgvCadastro.Location = new System.Drawing.Point(3, 3);
            this.DgvCadastro.Name = "DgvCadastro";
            this.DgvCadastro.Size = new System.Drawing.Size(766, 252);
            this.DgvCadastro.TabIndex = 0;
            // 
            // disciplinaDataGridViewTextBoxColumn
            // 
            this.disciplinaDataGridViewTextBoxColumn.DataPropertyName = "Disciplina";
            this.disciplinaDataGridViewTextBoxColumn.HeaderText = "Disciplina";
            this.disciplinaDataGridViewTextBoxColumn.Name = "disciplinaDataGridViewTextBoxColumn";
            // 
            // semestreDataGridViewTextBoxColumn
            // 
            this.semestreDataGridViewTextBoxColumn.DataPropertyName = "Semestre";
            this.semestreDataGridViewTextBoxColumn.HeaderText = "Semestre";
            this.semestreDataGridViewTextBoxColumn.Name = "semestreDataGridViewTextBoxColumn";
            // 
            // rADataGridViewTextBoxColumn
            // 
            this.rADataGridViewTextBoxColumn.DataPropertyName = "RA";
            this.rADataGridViewTextBoxColumn.HeaderText = "RA";
            this.rADataGridViewTextBoxColumn.Name = "rADataGridViewTextBoxColumn";
            // 
            // nomeDataGridViewTextBoxColumn
            // 
            this.nomeDataGridViewTextBoxColumn.DataPropertyName = "Nome";
            this.nomeDataGridViewTextBoxColumn.HeaderText = "Nome";
            this.nomeDataGridViewTextBoxColumn.Name = "nomeDataGridViewTextBoxColumn";
            // 
            // bimestreDataGridViewTextBoxColumn
            // 
            this.bimestreDataGridViewTextBoxColumn.DataPropertyName = "1 Bimestre";
            this.bimestreDataGridViewTextBoxColumn.HeaderText = "1 Bimestre";
            this.bimestreDataGridViewTextBoxColumn.Name = "bimestreDataGridViewTextBoxColumn";
            // 
            // bimestreDataGridViewTextBoxColumn1
            // 
            this.bimestreDataGridViewTextBoxColumn1.DataPropertyName = "2 Bimestre";
            this.bimestreDataGridViewTextBoxColumn1.HeaderText = "2 Bimestre";
            this.bimestreDataGridViewTextBoxColumn1.Name = "bimestreDataGridViewTextBoxColumn1";
            // 
            // bimestreDataGridViewTextBoxColumn2
            // 
            this.bimestreDataGridViewTextBoxColumn2.DataPropertyName = "3 Bimestre";
            this.bimestreDataGridViewTextBoxColumn2.HeaderText = "3 Bimestre";
            this.bimestreDataGridViewTextBoxColumn2.Name = "bimestreDataGridViewTextBoxColumn2";
            // 
            // bimestreDataGridViewTextBoxColumn3
            // 
            this.bimestreDataGridViewTextBoxColumn3.DataPropertyName = "4 Bimestre";
            this.bimestreDataGridViewTextBoxColumn3.HeaderText = "4 Bimestre";
            this.bimestreDataGridViewTextBoxColumn3.Name = "bimestreDataGridViewTextBoxColumn3";
            // 
            // mediaDataGridViewTextBoxColumn
            // 
            this.mediaDataGridViewTextBoxColumn.DataPropertyName = "Media";
            this.mediaDataGridViewTextBoxColumn.HeaderText = "Media";
            this.mediaDataGridViewTextBoxColumn.Name = "mediaDataGridViewTextBoxColumn";
            // 
            // conceitoDataGridViewTextBoxColumn
            // 
            this.conceitoDataGridViewTextBoxColumn.DataPropertyName = "Conceito";
            this.conceitoDataGridViewTextBoxColumn.HeaderText = "Conceito";
            this.conceitoDataGridViewTextBoxColumn.Name = "conceitoDataGridViewTextBoxColumn";
            // 
            // BscAgenda
            // 
            this.BscAgenda.DataMember = "Agenda";
            this.BscAgenda.DataSource = this.DtsCadastro;
            // 
            // DtsCadastro
            // 
            this.DtsCadastro.DataSetName = "Cadastro";
            this.DtsCadastro.Tables.AddRange(new System.Data.DataTable[] {
            this.DtbAgenda});
            // 
            // DtbAgenda
            // 
            this.DtbAgenda.Columns.AddRange(new System.Data.DataColumn[] {
            this.DtcIndice,
            this.DtcSemestre,
            this.DtcDisciplina,
            this.DtcRA,
            this.DtcNome,
            this.Dtc1Bim,
            this.Dtc2Bim,
            this.Dtc3Bim,
            this.Dtc4Bim,
            this.DtcMedia,
            this.DtcConceito});
            this.DtbAgenda.Constraints.AddRange(new System.Data.Constraint[] {
            new System.Data.UniqueConstraint("Constraint1", new string[] {
                        "Indice"}, false)});
            this.DtbAgenda.TableName = "Agenda";
            // 
            // DtcIndice
            // 
            this.DtcIndice.AutoIncrement = true;
            this.DtcIndice.ColumnName = "Indice";
            this.DtcIndice.DataType = typeof(int);
            this.DtcIndice.ReadOnly = true;
            // 
            // DtcSemestre
            // 
            this.DtcSemestre.ColumnName = "Semestre";
            // 
            // DtcDisciplina
            // 
            this.DtcDisciplina.ColumnName = "Disciplina";
            // 
            // DtcRA
            // 
            this.DtcRA.ColumnName = "RA";
            this.DtcRA.DataType = typeof(double);
            // 
            // DtcNome
            // 
            this.DtcNome.ColumnName = "Nome";
            // 
            // Dtc1Bim
            // 
            this.Dtc1Bim.ColumnName = "1 Bimestre";
            this.Dtc1Bim.DataType = typeof(double);
            // 
            // Dtc2Bim
            // 
            this.Dtc2Bim.ColumnName = "2 Bimestre";
            this.Dtc2Bim.DataType = typeof(double);
            // 
            // Dtc3Bim
            // 
            this.Dtc3Bim.ColumnName = "3 Bimestre";
            this.Dtc3Bim.DataType = typeof(double);
            // 
            // Dtc4Bim
            // 
            this.Dtc4Bim.ColumnName = "4 Bimestre";
            this.Dtc4Bim.DataType = typeof(double);
            // 
            // DtcMedia
            // 
            this.DtcMedia.ColumnName = "Media";
            this.DtcMedia.DataType = typeof(double);
            // 
            // DtcConceito
            // 
            this.DtcConceito.ColumnName = "Conceito";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.textoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 11;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // textoToolStripMenuItem
            // 
            this.textoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.porLinhaToolStripMenuItem,
            this.porColunaToolStripMenuItem});
            this.textoToolStripMenuItem.Name = "textoToolStripMenuItem";
            this.textoToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.textoToolStripMenuItem.Text = "Texto";
            // 
            // porLinhaToolStripMenuItem
            // 
            this.porLinhaToolStripMenuItem.Name = "porLinhaToolStripMenuItem";
            this.porLinhaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.porLinhaToolStripMenuItem.Text = "Por linha";
            this.porLinhaToolStripMenuItem.Click += new System.EventHandler(this.porLinhaToolStripMenuItem_Click);
            // 
            // porColunaToolStripMenuItem
            // 
            this.porColunaToolStripMenuItem.Name = "porColunaToolStripMenuItem";
            this.porColunaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.porColunaToolStripMenuItem.Text = "Por coluna";
            this.porColunaToolStripMenuItem.Click += new System.EventHandler(this.porColunaToolStripMenuItem_Click);
            // 
            // Frm_Cadastramento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(800, 543);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Btn_Cadastro);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Frm_Cadastramento";
            this.Text = "Cadastro";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_Cadastramento_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvCadastro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BscAgenda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtsCadastro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtbAgenda)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox Tbx_1Bim;
        private System.Windows.Forms.TextBox Tbx_2Bim;
        private System.Windows.Forms.TextBox Tbx_3Bim;
        private System.Windows.Forms.TextBox Tbx_4Bim;
        private System.Windows.Forms.TextBox Tbx_Nome;
        private System.Windows.Forms.TextBox Tbx_RA;
        private System.Windows.Forms.TextBox Tbx_Semestre;
        private System.Windows.Forms.TextBox Tbx_Disciplina;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Tbx_Filtro;
        private System.Windows.Forms.Button Btn_Cadastro;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox Cbx_Procurar;
        private System.Data.DataSet DtsCadastro;
        private System.Data.DataTable DtbAgenda;
        private System.Data.DataColumn DtcIndice;
        private System.Data.DataColumn DtcSemestre;
        private System.Data.DataColumn DtcDisciplina;
        private System.Data.DataColumn DtcRA;
        private System.Data.DataColumn DtcNome;
        private System.Data.DataColumn Dtc1Bim;
        private System.Data.DataColumn Dtc2Bim;
        private System.Data.DataColumn Dtc3Bim;
        private System.Data.DataColumn Dtc4Bim;
        private System.Data.DataColumn DtcMedia;
        private System.Data.DataColumn DtcConceito;
        private System.Windows.Forms.DataGridView DgvCadastro;
        private System.Windows.Forms.BindingSource BscAgenda;
        private System.Windows.Forms.DataGridViewTextBoxColumn disciplinaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn semestreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bimestreDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bimestreDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn bimestreDataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn bimestreDataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn mediaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn conceitoDataGridViewTextBoxColumn;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem textoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem porLinhaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem porColunaToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}

