namespace Lab9;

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

    private TextBox txtNumber;
    private TextBox txtArea;
    private TextBox txtElectricity;
    private Label lblNumber;
    private Label lblArea;
    private Label lblRooms;
    private Label lblElectricity;
    private Button btnAdd;
    private Button btnSave;
    private ListBox listBoxApartments;
    private ComboBox comboRooms;

    private void InitializeComponent()
    {
        this.txtNumber = new TextBox();
        this.txtArea = new TextBox();
        this.txtElectricity = new TextBox();
        this.lblNumber = new Label();
        this.lblArea = new Label();
        this.lblRooms = new Label();
        this.lblElectricity = new Label();
        this.btnAdd = new Button();
        this.btnSave = new Button();
        this.listBoxApartments = new ListBox();
        this.comboRooms = new ComboBox();
        this.SuspendLayout();

        // lblNumber
        this.lblNumber.Location = new System.Drawing.Point(20, 0);
        this.lblNumber.Size = new System.Drawing.Size(150, 20);
        this.lblNumber.Text = "Номер квартири:";

        // txtNumber
        this.txtNumber.Location = new System.Drawing.Point(20, 20);
        this.txtNumber.Size = new System.Drawing.Size(150, 20);

        // lblArea
        this.lblArea.Location = new System.Drawing.Point(20, 50);
        this.lblArea.Size = new System.Drawing.Size(150, 20);
        this.lblArea.Text = "Площа (м²):";

        // txtArea
        this.txtArea.Location = new System.Drawing.Point(20, 70);
        this.txtArea.Size = new System.Drawing.Size(150, 20);

        // lblRooms
        this.lblRooms.Location = new System.Drawing.Point(20, 100);
        this.lblRooms.Size = new System.Drawing.Size(150, 20);
        this.lblRooms.Text = "Кількість кімнат:";

        // comboRooms
        this.comboRooms.Location = new System.Drawing.Point(20, 120);
        this.comboRooms.Size = new System.Drawing.Size(100, 21);
        this.comboRooms.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboRooms.Items.AddRange(new string[] { "1", "2", "3" });
        this.comboRooms.SelectedIndex = 0;

        // lblElectricity
        this.lblElectricity.Location = new System.Drawing.Point(20, 150);
        this.lblElectricity.Size = new System.Drawing.Size(150, 20);
        this.lblElectricity.Text = "Електроенергія (кВт·год):";

        // txtElectricity
        this.txtElectricity.Location = new System.Drawing.Point(20, 170);
        this.txtElectricity.Size = new System.Drawing.Size(150, 20);

        // btnAdd
        this.btnAdd.Location = new System.Drawing.Point(20, 200);
        this.btnAdd.Size = new System.Drawing.Size(150, 30);
        this.btnAdd.Text = "Додати квартиру";
        this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

        // btnSave
        this.btnSave.Location = new System.Drawing.Point(20, 235);
        this.btnSave.Size = new System.Drawing.Size(150, 30);
        this.btnSave.Text = "Зберегти зміни";
        this.btnSave.Click += new EventHandler(this.btnSave_Click);

        // listBoxApartments
        this.listBoxApartments.Location = new System.Drawing.Point(200, 20);
        this.listBoxApartments.Size = new System.Drawing.Size(500, 150);
        this.listBoxApartments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.listBoxApartments.SelectedIndexChanged += new EventHandler(this.listBoxApartments_SelectedIndexChanged);

        this.MinimumSize = new System.Drawing.Size(650, 240);

        // Form1
        this.ClientSize = new System.Drawing.Size(830, 500);
        this.Controls.Add(this.lblNumber);
        this.Controls.Add(this.txtNumber);
        this.Controls.Add(this.lblArea);
        this.Controls.Add(this.txtArea);
        this.Controls.Add(this.lblRooms);
        this.Controls.Add(this.comboRooms);
        this.Controls.Add(this.lblElectricity);
        this.Controls.Add(this.txtElectricity);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.listBoxApartments);
        this.Text = "Додавання квартир";
        this.MouseDown += Form1_MouseDown;
        this.MouseMove += Form1_MouseMove;
        this.MouseUp += Form1_MouseUp;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
    
    #endregion
}