namespace Lab10;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private TextBox txtNumber, txtArea, txtElectricity;
    private ComboBox comboRooms;
    private Button btnAdd, btnSave, btnAuthor;
    private ListBox listBoxApartments;
    private Label lblSummary, lblNumber, lblArea, lblRooms, lblElectricity;

    private void InitializeComponent()
        {
            this.txtNumber = new TextBox();
            this.txtArea = new TextBox();
            this.txtElectricity = new TextBox();
            this.comboRooms = new ComboBox();
            this.btnAdd = new Button();
            this.btnSave = new Button();
            this.btnAuthor = new Button();
            this.listBoxApartments = new ListBox();
            this.lblSummary = new Label();
            this.lblNumber = new Label();
            this.lblArea = new Label();
            this.lblRooms = new Label();
            this.lblElectricity = new Label();

            this.SuspendLayout();

            // Labels
            lblNumber.Text = "Номер квартири:"; lblNumber.Location = new System.Drawing.Point(20, 0);
            lblArea.Text = "Площа (м²):"; lblArea.Location = new System.Drawing.Point(20, 50);
            lblRooms.Text = "Кількість кімнат:"; lblRooms.Location = new System.Drawing.Point(20, 100);
            lblRooms.Size = new System.Drawing.Size(150, 20);
            lblElectricity.Text = "Електроенергія (кВт·год):"; lblElectricity.Location = new System.Drawing.Point(20, 150);
            lblElectricity.Size = new System.Drawing.Size(150, 20);
            lblSummary.Text = "Підсумкова інформація"; lblSummary.Location = new System.Drawing.Point(20, 300); lblSummary.AutoSize = true;
            lblSummary.Size = new System.Drawing.Size(150, 20);

            // TextBoxes
            txtNumber.Location = new System.Drawing.Point(20, 22); txtNumber.Size = new System.Drawing.Size(150, 20);
            txtArea.Location = new System.Drawing.Point(20, 72); txtArea.Size = new System.Drawing.Size(150, 20);
            txtElectricity.Location = new System.Drawing.Point(20, 172); txtElectricity.Size = new System.Drawing.Size(150, 20);

            // ComboBox
            comboRooms.Location = new System.Drawing.Point(20, 120); comboRooms.Size = new System.Drawing.Size(100, 21);
            comboRooms.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRooms.Items.AddRange(new string[] { "1", "2", "3" }); comboRooms.SelectedIndex = 0;

            // Buttons
            btnAdd.Text = "Додати квартиру"; btnAdd.Location = new System.Drawing.Point(20, 210); btnAdd.Size = new System.Drawing.Size(150, 30);
            btnAdd.Click += btnAdd_Click;

            btnSave.Text = "Зберегти зміни"; btnSave.Location = new System.Drawing.Point(20, 250); btnSave.Size = new System.Drawing.Size(150, 30);
            btnSave.Click += btnSave_Click;

            btnAuthor.Text = "Автор"; btnAuthor.Location = new System.Drawing.Point(20, 350); btnAuthor.Size = new System.Drawing.Size(150, 30);
            btnAuthor.Click += btnAuthor_Click;

            // ListBox
            listBoxApartments.Location = new System.Drawing.Point(200, 20); listBoxApartments.Size = new System.Drawing.Size(400, 200);
            listBoxApartments.SelectedIndexChanged += listBoxApartments_SelectedIndexChanged;

            // Form
            this.ClientSize = new System.Drawing.Size(650, 450);
            this.Controls.AddRange(new Control[] {
                lblNumber, txtNumber, lblArea, txtArea, lblRooms, comboRooms,
                lblElectricity, txtElectricity, btnAdd, btnSave, listBoxApartments,
                lblSummary, btnAuthor
            });
            this.Text = "Квартири";
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    
    #endregion
}