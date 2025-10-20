using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SuperheroDatabase
{
    public partial class MainForm : Form
    {
        BindingList<Superhero> heroes = new BindingList<Superhero>();
        string filePath = "superheroes.txt";

        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadAll();

            dgv.DataSource = heroes;
        }

        #region AddButton
        private void AddBtn(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(H_ID.Text) ||
                    string.IsNullOrWhiteSpace(H_Name.Text) ||
                    string.IsNullOrWhiteSpace(H_Age.Text) ||
                    string.IsNullOrWhiteSpace(H_SuperPower.Text) ||
                    string.IsNullOrWhiteSpace(H_ExamScore.Text))
                {
                    MessageBox.Show("There should be a value in add the fields");
                    return;
                }

                if (!int.TryParse(H_Age.Text, out int age) || age <= 0)
                {
                    MessageBox.Show("That's not a valid age");
                    return;
                }

                if (!int.TryParse(H_ExamScore.Text, out int score) || score < 0 || score > 100)
                {
                    MessageBox.Show("Your score should be between 0 and 100");
                    return;
                }

                if (heroes.Any(h => h.Hero_ID.Equals(H_ID.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Unfortunately this ID already exists");
                    return;
                }

                var hero = new Superhero
                {
                    Hero_ID = H_ID.Text.Trim(),
                    Name = H_Name.Text.Trim(),
                    Age = age,
                    Superpower = H_SuperPower.Text.Trim(),
                    Exam_Score = score
                };
                hero.RecalculateRank();

                heroes.Add(hero);
                SaveAll();
                RefreshGrid();

                MessageBox.Show($"Added Hero: {hero.Name} ({hero.Rank})");
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"There was an issue adding this hero: {ex.Message}\tPlease try again");
            }

            MessageBox.Show($"Data saved to: {Path.GetFullPath(filePath)}");

        }
        #endregion

        #region UpdateButton
        private void UpdateBtn(object sender, EventArgs e)
        {
            try
            {
                string id = H_ID.Text.Trim();

                if (string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("You need to input the hero ID to update that hero");
                    return;
                }

                var hero = heroes.FirstOrDefault(h => h.Hero_ID.Equals(id, StringComparison.OrdinalIgnoreCase));

                if (hero == null)
                {
                    MessageBox.Show("Hmm... that hero isn't in our database, please try again");
                    return;
                }

                if (!int.TryParse(H_Age.Text.Trim(), out int age) || age <= 0)
                {
                    MessageBox.Show("Please put an appropriate age, e.g, 16");
                    return;
                }

                if (!int.TryParse(H_ExamScore.Text.Trim(), out int score) || score < 0 || score > 100)
                {
                    MessageBox.Show("Your exam mark should range between 0 and 100");
                    return;
                }

                hero.Name = H_Name.Text.Trim();
                hero.Age = age;
                hero.Superpower = H_SuperPower.Text.Trim();
                hero.Exam_Score = score;
                hero.RecalculateRank();

                SaveAll();
                RefreshGrid();

                MessageBox.Show($"Updated {hero.Hero_ID}: {hero.Name} → {hero.Rank}");
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating hero: {ex.Message}");
            }
        }
        #endregion

        #region DeleteButton
        private void DeleteBtn(object sender, EventArgs e)
        {
            try
            {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a hero to delete.");
                    return;
                }

                var hero = dgv.SelectedRows[0].DataBoundItem as Superhero;
                if (hero == null) return;

                var confirm = MessageBox.Show(
                    $"Confirm to deleting: {hero.Name} ({hero.Hero_ID})?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    heroes.Remove(hero);
                    SaveAll();
                    RefreshGrid();
                    MessageBox.Show("Hero has been deleted");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"There was an error deleting hero: {ex.Message}");
            }
        }
        #endregion

        #region ViewALlButton
        private void ViewAllBtn(object sender, EventArgs e)
        {
            LoadAll();

            dgv.DataSource = heroes;
            dgv.Refresh();
        }
        #endregion

        private void ClearInputs()
        {
            H_ID.Clear();
            H_Name.Clear();
            H_Age.Clear();
            H_SuperPower.Clear();
            H_ExamScore.Clear();
        }

        private void SaveAll()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    foreach (var hero in heroes)
                    {
                        writer.WriteLine($"{hero.Hero_ID},{hero.Name},{hero.Age},{hero.Superpower},{hero.Exam_Score},{hero.Rank},{hero.Threat_Level}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAll()
        {
            if (!File.Exists(filePath)) return;

            try
            {
                heroes.Clear();

                foreach (var line in File.ReadAllLines(filePath))
                {
                    var parts = line.Split(',');

                    if (parts.Length == 7)
                    {
                        heroes.Add(new Superhero
                        {
                            Hero_ID = parts[0],
                            Name = parts[1],
                            Age = int.Parse(parts[2]),
                            Superpower = parts[3],
                            Exam_Score = int.Parse(parts[4]),
                            Rank = parts[5],
                            Threat_Level = parts[6]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"There's a problem loading the data: {ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void RefreshGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = heroes;
        }
        #region GenerateSummaryButton
        private void GenerateSummaryBtn(object sender, EventArgs e)
        {
            try
            {
                if (heroes.Count == 0)
                {
                    MessageBox.Show("No heroes found. Add heroes before generating a summary.");
                    return;
                }

                // Calculations
                int totalHeroes = heroes.Count;
                double averageAge = heroes.Average(h => h.Age);
                double averageScore = heroes.Average(h => h.Exam_Score);

                int countS = heroes.Count(h => h.Rank == "S-Rank");
                int countA = heroes.Count(h => h.Rank == "A-Rank");
                int countB = heroes.Count(h => h.Rank == "B-Rank");
                int countC = heroes.Count(h => h.Rank == "C-Rank");

                // Create the summary text
                string summaryText =
                    $"=== SUPERHERO SUMMARY REPORT ==={Environment.NewLine}" +
                    $"Generated On: {DateTime.Now}{Environment.NewLine}{Environment.NewLine}" +
                    $"Total Heroes: {totalHeroes}{Environment.NewLine}" +
                    $"Average Age: {averageAge:F2}{Environment.NewLine}" +
                    $"Average Exam Score: {averageScore:F2}{Environment.NewLine}{Environment.NewLine}" +
                    $"Rank Distribution:{Environment.NewLine}" +
                    $"   S-Rank: {countS}{Environment.NewLine}" +
                    $"   A-Rank: {countA}{Environment.NewLine}" +
                    $"   B-Rank: {countB}{Environment.NewLine}" +
                    $"   C-Rank: {countC}{Environment.NewLine}{Environment.NewLine}" +
                    $"Keep training heroes to improve your overall rank power!";

                // Save to file
                File.WriteAllText("summary.txt", summaryText);

                // Display summary
                MessageBox.Show(summaryText, "Summary Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating summary: {ex.Message}", "Summary Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

    }
}
