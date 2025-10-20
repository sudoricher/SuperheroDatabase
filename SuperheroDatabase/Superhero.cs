using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperheroDatabase
{
    public class Superhero
    {
        public string Hero_ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Superpower { get; set; }
        public double Exam_Score { get; set; }
        public string Rank { get; set; }
        public string Threat_Level { get; set; }

        public void RecalculateRank()
        {
            if (Exam_Score >= 81)
            {
                Rank = "S-Rank";
                Threat_Level = "Finals Week";
            }
            else if (Exam_Score >= 61)
            {
                Rank = "A-Rank";
                Threat_Level = "Midterm Madness";
            }
            else if (Exam_Score >= 41)
            {
                Rank = "B-Rank";
                Threat_Level = "Group Project Gone Wrong";
            }
            else
            {
                Rank = "C-Rank";
                Threat_Level = "Pop Quiz";
            }
        }

        public override string ToString()
        {
            return $"{Hero_ID},{Name},{Age},{Superpower},{Exam_Score},{Rank},{Threat_Level}";
        }

        public static Superhero FromString(string line)
        {
            var data = line.Split(',');
            return new Superhero
            {
                Hero_ID = data[0],
                Name = data[1],
                Age = int.Parse(data[2]),
                Superpower = data[3],
                Exam_Score = double.Parse(data[4]),
                Rank = data[5],
                Threat_Level = data[6]
            };
        }
    }

}
