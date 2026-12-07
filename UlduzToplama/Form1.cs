namespace UlduzToplama;

public partial class Form1 : Form
{
    private const int GameSeconds = 30;   // oyunun müddəti (saniyə)
    private readonly Random _random = new Random();
    private int _score;
    private int _timeLeft;

    public Form1()
    {
        InitializeComponent();
        btnStar.Visible = false;
    }

    // 1) "Başla" düyməsi
    private void btnStart_Click(object? sender, EventArgs e)
    {
        _score = 0;
        _timeLeft = GameSeconds;
        lblScore.Text = $"Xal: {_score}";
        lblTime.Text = $"Vaxt: {_timeLeft}";

        btnStart.Enabled = false;      // oyun gedərkən düymə passiv olur
        MoveStar();
        btnStar.Visible = true;

        timerGame.Start();             // hər 1 saniyədə geri say
        timerStar.Start();             // hər 0.8 saniyədə ulduz yer dəyişir
    }

    // 2) Ulduz hər 0.8 saniyədə təsadüfi yeni yerə keçir
    private void timerStar_Tick(object? sender, EventArgs e)
    {
        MoveStar();
    }

    // 3) Ulduza basanda xal artır və ulduz yeni yerə keçir
    private void btnStar_Click(object? sender, EventArgs e)
    {
        _score++;
        lblScore.Text = $"Xal: {_score}";
        MoveStar();

        // 0.8 saniyəlik sayğacı sıfırdan başladırıq
        timerStar.Stop();
        timerStar.Start();
    }

    // Vaxt sayğacı
    private void timerGame_Tick(object? sender, EventArgs e)
    {
        _timeLeft--;
        lblTime.Text = $"Vaxt: {_timeLeft}";

        if (_timeLeft <= 0)
        {
            EndGame();
        }
    }

    // 4) + 5) Oyunun bitməsi
    private void EndGame()
    {
        timerGame.Stop();
        timerStar.Stop();
        btnStar.Visible = false;

        MessageBox.Show($"Oyun bitdi!\nYekun xal: {_score}",
                        "Nəticə",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

        btnStart.Enabled = true;       // "Başla" yenidən aktivdir
    }

    // Ulduzu oyun sahəsində təsadüfi yerə köçürür
    private void MoveStar()
    {
        int minY = panelTop.Height + 5;
        int maxX = Math.Max(1, ClientSize.Width - btnStar.Width - 5);
        int maxY = Math.Max(minY + 1, ClientSize.Height - btnStar.Height - 5);

        btnStar.Location = new Point(_random.Next(5, maxX), _random.Next(minY, maxY));
    }
}
