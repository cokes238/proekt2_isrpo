using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void RecommendButton_Click(object sender, EventArgs e)
    {
        string genre = genreComboBox.Text;
        string difficulty = difficultyComboBox.Text;
        bool multiplayer = multiplayerCheckBox.Checked;
        decimal price = priceNumericUpDown.Value;

        string recommendedGame = "";

        // RPG игры
        if (genre == "RPG")
        {
            if (difficulty == "Легкая")
                recommendedGame = "Stardew Valley";
            else if (difficulty == "Средняя")
                recommendedGame = "Skyrim";
            else if (difficulty == "Сложная")
                recommendedGame = "Dark Souls III";
            else
                recommendedGame = "The Witcher 3";
        }
        // Экшен игры
        else if (genre == "Экшен")
        {
            if (multiplayer && price > 30)
                recommendedGame = "Call of Duty: Warzone";
            else if (multiplayer)
                recommendedGame = "Apex Legends";
            else if (difficulty == "Сложная")
                recommendedGame = "Doom Eternal";
            else
                recommendedGame = "Grand Theft Auto V";
        }
        // Стратегии
        else if (genre == "Стратегия")
        {
            if (multiplayer)
                recommendedGame = "StarCraft II";
            else if (difficulty == "Сложная")
                recommendedGame = "XCOM 2";
            else
                recommendedGame = "Civilization VI";
        }
        // Гонки
        else if (genre == "Гонки")
        {
            if (multiplayer)
                recommendedGame = "Forza Horizon 5";
            else if (price < 20)
                recommendedGame = "Need for Speed: Most Wanted";
            else
                recommendedGame = "F1 2023";
        }
        // Инди игры
        else if (genre == "Инди")
        {
            if (price < 10)
                recommendedGame = "Terraria";
            else if (difficulty == "Сложная")
                recommendedGame = "Hollow Knight";
            else if (multiplayer)
                recommendedGame = "Among Us";
            else
                recommendedGame = "Hades";
        }

        resultLabel.Text = $"Рекомендуем: {recommendedGame}";
    }
}