namespace UlduzToplama;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        panelTop = new Panel();
        btnStart = new Button();
        lblScore = new Label();
        lblTime = new Label();
        btnStar = new Button();
        timerGame = new System.Windows.Forms.Timer(components);
        timerStar = new System.Windows.Forms.Timer(components);
        panelTop.SuspendLayout();
        SuspendLayout();
        // 
        // panelTop
        // 
        panelTop.BorderStyle = BorderStyle.FixedSingle;
        panelTop.Controls.Add(btnStart);
        panelTop.Controls.Add(lblScore);
        panelTop.Controls.Add(lblTime);
        panelTop.Dock = DockStyle.Top;
        panelTop.Location = new Point(0, 0);
        panelTop.Name = "panelTop";
        panelTop.Size = new Size(765, 65);
        panelTop.TabIndex = 0;
        // 
        // btnStart
        // 
        btnStart.Font = new Font("Segoe UI", 11F);
        btnStart.Location = new Point(15, 12);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(134, 42);
        btnStart.TabIndex = 0;
        btnStart.Text = "Başla";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        // 
        // lblScore
        // 
        lblScore.AutoSize = true;
        lblScore.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblScore.Location = new Point(185, 19);
        lblScore.Name = "lblScore";
        lblScore.Size = new Size(71, 25);
        lblScore.TabIndex = 1;
        lblScore.Text = "Xal: 0";
        // 
        // lblTime
        // 
        lblTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTime.AutoSize = true;
        lblTime.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTime.Location = new Point(570, 19);
        lblTime.Name = "lblTime";
        lblTime.Size = new Size(104, 25);
        lblTime.TabIndex = 2;
        lblTime.Text = "Vaxt: 30";
        // 
        // btnStar
        // 
        btnStar.Font = new Font("Segoe UI Symbol", 22F);
        btnStar.ForeColor = Color.FromArgb(245, 176, 0);
        btnStar.Location = new Point(400, 270);
        btnStar.Name = "btnStar";
        btnStar.Size = new Size(67, 67);
        btnStar.TabIndex = 1;
        btnStar.Text = "★";
        btnStar.UseVisualStyleBackColor = true;
        btnStar.Click += btnStar_Click;
        // 
        // timerGame
        // 
        timerGame.Interval = 1000;
        timerGame.Tick += timerGame_Tick;
        // 
        // timerStar
        // 
        timerStar.Interval = 800;
        timerStar.Tick += timerStar_Tick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(765, 560);
        Controls.Add(btnStar);
        Controls.Add(panelTop);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ulduz toplama";
        panelTop.ResumeLayout(false);
        panelTop.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel panelTop;
    private Button btnStart;
    private Label lblScore;
    private Label lblTime;
    private Button btnStar;
    private System.Windows.Forms.Timer timerGame;
    private System.Windows.Forms.Timer timerStar;
}
