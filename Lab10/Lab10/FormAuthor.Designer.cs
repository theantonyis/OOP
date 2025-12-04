using System.ComponentModel;

namespace Lab10;

partial class FormAuthor
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.Text = "Автор роботи";
        this.ClientSize = new System.Drawing.Size(300, 150);

        Label lblAuthor = new Label();
        lblAuthor.Text = "Автор: Костанюк А.В.\nЛабораторна робота №10";
        lblAuthor.AutoSize = true;
        lblAuthor.Location = new System.Drawing.Point(20, 20);
        this.Controls.Add(lblAuthor);
    }

    #endregion
}