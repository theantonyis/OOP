namespace Lab8;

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
    private TextBox txtRooms;
    private TextBox txtElectricity;
    private Button btnAdd;
    private ListBox listBoxApartments;

    private void InitializeComponent()
    {
        this.txtNumber = new TextBox();
        this.txtArea = new TextBox();
        this.txtRooms = new TextBox();
        this.txtElectricity = new TextBox();
        this.btnAdd = new Button();
        this.listBoxApartments = new ListBox();
        this.SuspendLayout();

        // txtNumber
        this.txtNumber.Location = new System.Drawing.Point(20, 20);
        this.txtNumber.Size = new System.Drawing.Size(150, 20);
        this.txtNumber.PlaceholderText = "Номер квартири";

        // txtArea
        this.txtArea.Location = new System.Drawing.Point(20, 50);
        this.txtArea.Size = new System.Drawing.Size(150, 20);
        this.txtArea.PlaceholderText = "Площа (м²)";

        // txtRooms
        this.txtRooms.Location = new System.Drawing.Point(20, 80);
        this.txtRooms.Size = new System.Drawing.Size(150, 20);
        this.txtRooms.PlaceholderText = "Кімнат";

        // txtElectricity
        this.txtElectricity.Location = new System.Drawing.Point(20, 110);
        this.txtElectricity.Size = new System.Drawing.Size(150, 20);
        this.txtElectricity.PlaceholderText = "Електроенергія (кВт·год)";

        // btnAdd
        this.btnAdd.Location = new System.Drawing.Point(20, 140);
        this.btnAdd.Size = new System.Drawing.Size(150, 30);
        this.btnAdd.Text = "Додати квартиру";
        this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

        // listBoxApartments
        this.listBoxApartments.Location = new System.Drawing.Point(200, 20);
        this.listBoxApartments.Size = new System.Drawing.Size(400, 150);
        this.listBoxApartments.Anchor = System.Windows.Forms.AnchorStyles.Top 
                                        | System.Windows.Forms.AnchorStyles.Bottom 
                                        | System.Windows.Forms.AnchorStyles.Left 
                                        | System.Windows.Forms.AnchorStyles.Right;
        
        this.MinimumSize = new System.Drawing.Size(650, 240);

        // Form1
        this.ClientSize = new System.Drawing.Size(630, 200);
        this.Controls.Add(this.txtNumber);
        this.Controls.Add(this.txtArea);
        this.Controls.Add(this.txtRooms);
        this.Controls.Add(this.txtElectricity);
        this.Controls.Add(this.btnAdd);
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