partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private ComboBox genreComboBox;
    private ComboBox difficultyComboBox;
    private CheckBox multiplayerCheckBox;
    private NumericUpDown priceNumericUpDown;
    private Button recommendButton;
    private Label resultLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.genreComboBox = new ComboBox();
        this.difficultyComboBox = new ComboBox();
        this.multiplayerCheckBox = new CheckBox();
        this.priceNumericUpDown = new NumericUpDown();
        this.recommendButton = new Button();
        this.resultLabel = new Label();

        // Настройка формы
        this.Text = "Подбор компьютерной игры";
        this.Size = new Size(400, 350);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Жанр
        var genreLabel = new Label { Text = "Жанр:", Location = new Point(20, 20), Size = new Size(100, 20) };
        genreComboBox.Location = new Point(120, 20);
        genreComboBox.Size = new Size(200, 25);
        genreComboBox.Items.AddRange(new object[] { "Экшен", "RPG", "Стратегия", "Гонки", "Инди" });

        // Сложность
        var difficultyLabel = new Label { Text = "Сложность:", Location = new Point(20, 60), Size = new Size(100, 20) };
        difficultyComboBox.Location = new Point(120, 60);
        difficultyComboBox.Size = new Size(200, 25);
        difficultyComboBox.Items.AddRange(new object[] { "Легкая", "Средняя", "Сложная" });

        // Мультиплеер
        multiplayerCheckBox.Text = "Мультиплеер";
        multiplayerCheckBox.Location = new Point(120, 100);
        multiplayerCheckBox.Size = new Size(150, 25);

        // Бюджет
        var priceLabel = new Label { Text = "Макс. цена ($):", Location = new Point(20, 140), Size = new Size(100, 20) };
        priceNumericUpDown.Location = new Point(120, 140);
        priceNumericUpDown.Size = new Size(100, 25);
        priceNumericUpDown.Minimum = 0;
        priceNumericUpDown.Maximum = 100;
        priceNumericUpDown.Value = 50;

        // Кнопка
        recommendButton.Text = "Подобрать игру";
        recommendButton.Location = new Point(120, 180);
        recommendButton.Size = new Size(150, 30);
        recommendButton.Click += RecommendButton_Click;

        // Результат
        resultLabel.Location = new Point(20, 230);
        resultLabel.Size = new Size(350, 80);
        resultLabel.Text = "Выберите параметры и нажмите кнопку";

        // Добавление элементов на форму
        this.Controls.AddRange(new Control[] {
            genreLabel, genreComboBox,
            difficultyLabel, difficultyComboBox,
            multiplayerCheckBox,
            priceLabel, priceNumericUpDown,
            recommendButton,
            resultLabel
        });

        ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).BeginInit();
        this.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).EndInit();
        this.ResumeLayout(false);
    }
}