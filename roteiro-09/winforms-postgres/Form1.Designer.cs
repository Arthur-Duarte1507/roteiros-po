using System.Windows.Forms;

namespace WinFormsPostgres;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtNome;
    private TextBox txtSobrenome;
    private Button btnSalvar;
    private Button btnListar;
    private Button btnExcluir;
    private ListBox listUsuarios;
    private Label lblNome;
    private Label lblSobrenome;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        txtNome = new TextBox();
        txtSobrenome = new TextBox();
        btnSalvar = new Button();
        btnListar = new Button();
        btnExcluir = new Button();
        listUsuarios = new ListBox();
        lblNome = new Label();
        lblSobrenome = new Label();
        SuspendLayout();
        // 
        // lblNome
        // 
        lblNome.AutoSize = true;
        lblNome.Location = new System.Drawing.Point(12, 15);
        lblNome.Name = "lblNome";
        lblNome.Size = new System.Drawing.Size(42, 15);
        lblNome.TabIndex = 0;
        lblNome.Text = "Nome:";
        // 
        // txtNome
        // 
        txtNome.Location = new System.Drawing.Point(90, 12);
        txtNome.Name = "txtNome";
        txtNome.Size = new System.Drawing.Size(240, 23);
        txtNome.TabIndex = 1;
        // 
        // lblSobrenome
        // 
        lblSobrenome.AutoSize = true;
        lblSobrenome.Location = new System.Drawing.Point(12, 52);
        lblSobrenome.Name = "lblSobrenome";
        lblSobrenome.Size = new System.Drawing.Size(72, 15);
        lblSobrenome.TabIndex = 2;
        lblSobrenome.Text = "Sobrenome:";
        // 
        // txtSobrenome
        // 
        txtSobrenome.Location = new System.Drawing.Point(90, 49);
        txtSobrenome.Name = "txtSobrenome";
        txtSobrenome.Size = new System.Drawing.Size(240, 23);
        txtSobrenome.TabIndex = 3;
        // 
        // btnSalvar
        // 
        btnSalvar.Location = new System.Drawing.Point(12, 90);
        btnSalvar.Name = "btnSalvar";
        btnSalvar.Size = new System.Drawing.Size(80, 27);
        btnSalvar.TabIndex = 4;
        btnSalvar.Text = "Salvar";
        btnSalvar.UseVisualStyleBackColor = true;
        btnSalvar.Click += btnSalvar_Click;
        // 
        // btnListar
        // 
        btnListar.Location = new System.Drawing.Point(104, 90);
        btnListar.Name = "btnListar";
        btnListar.Size = new System.Drawing.Size(80, 27);
        btnListar.TabIndex = 5;
        btnListar.Text = "Listar";
        btnListar.UseVisualStyleBackColor = true;
        btnListar.Click += btnListar_Click;
        // 
        // btnExcluir
        // 
        btnExcluir.Location = new System.Drawing.Point(196, 90);
        btnExcluir.Name = "btnExcluir";
        btnExcluir.Size = new System.Drawing.Size(80, 27);
        btnExcluir.TabIndex = 6;
        btnExcluir.Text = "Excluir";
        btnExcluir.UseVisualStyleBackColor = true;
        btnExcluir.Click += btnExcluir_Click;
        // 
        // listUsuarios
        // 
        listUsuarios.FormattingEnabled = true;
        listUsuarios.ItemHeight = 15;
        listUsuarios.Location = new System.Drawing.Point(12, 132);
        listUsuarios.Name = "listUsuarios";
        listUsuarios.Size = new System.Drawing.Size(318, 214);
        listUsuarios.TabIndex = 7;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(350, 365);
        Controls.Add(listUsuarios);
        Controls.Add(btnExcluir);
        Controls.Add(btnListar);
        Controls.Add(btnSalvar);
        Controls.Add(txtSobrenome);
        Controls.Add(lblSobrenome);
        Controls.Add(txtNome);
        Controls.Add(lblNome);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "WinForms - PostgreSQL";
        ResumeLayout(false);
        PerformLayout();
    }
}
