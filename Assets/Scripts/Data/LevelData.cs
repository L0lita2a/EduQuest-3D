using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Question
{
    public int id;
    public string text;
    public string[] options;
    public int correctIndex;
    public string subject;
    public int points;
}

[System.Serializable]
public class LevelData
{
    public int id;
    public string name;
    public string subject;
    public string description;
    public Color groundColor;
    public int gemCount;
    public int requiredScore;
    public List<Question> questions;
}

public static class AllLevels
{
    public static LevelData[] Levels = new LevelData[]
    {
        new LevelData {
            id = 1,
            name = "Math Kingdom",
            subject = "Mathematics",
            description = "Explore the Math Kingdom and solve arithmetic puzzles!",
            gemCount = 5,
            requiredScore = 200,
            groundColor = new Color(0.29f, 0.87f, 0.50f),
            questions = new List<Question>
            {
                new Question { id=1, text="What is 7 x 8?",
                    options=new[]{"48","54","56","64"}, correctIndex=2, subject="math", points=50 },
                new Question { id=2, text="What is 144 / 12?",
                    options=new[]{"10","11","12","13"}, correctIndex=2, subject="math", points=50 },
                new Question { id=3, text="What is 25% of 80?",
                    options=new[]{"15","20","25","30"}, correctIndex=1, subject="math", points=60 },
                new Question { id=4, text="What is 3^2 + 4^2?",
                    options=new[]{"25","30","35","49"}, correctIndex=0, subject="math", points=60 },
                new Question { id=5, text="A triangle with sides 3, 4, 5 is?",
                    options=new[]{"Equilateral","Isosceles","Right","Obtuse"}, correctIndex=2, subject="math", points=70 },
            }
        },
        new LevelData {
            id = 2,
            name = "Science Caves",
            subject = "Science",
            description = "Discover the secrets of the universe in the Science Caves!",
            gemCount = 5,
            requiredScore = 250,
            groundColor = new Color(0.38f, 0.65f, 0.98f),
            questions = new List<Question>
            {
                new Question { id=6, text="Chemical symbol for water?",
                    options=new[]{"WA","HO","H2O","H2"}, correctIndex=2, subject="science", points=50 },
                new Question { id=7, text="How many planets in our Solar System?",
                    options=new[]{"7","8","9","10"}, correctIndex=1, subject="science", points=50 },
                new Question { id=8, text="Gas plants use for photosynthesis?",
                    options=new[]{"Oxygen","Nitrogen","Carbon Dioxide","Hydrogen"}, correctIndex=2, subject="science", points=60 },
                new Question { id=9, text="Approximate speed of light?",
                    options=new[]{"300,000 km/s","150,000 km/s","500,000 km/s","100,000 km/s"}, correctIndex=0, subject="science", points=70 },
                new Question { id=10, text="Powerhouse of the cell?",
                    options=new[]{"Nucleus","Ribosome","Mitochondria","Vacuole"}, correctIndex=2, subject="science", points=70 },
            }
        },
        new LevelData {
            id = 3,
            name = "Word Wonderland",
            subject = "Language Arts",
            description = "Journey through Word Wonderland and master the English language!",
            gemCount = 5,
            requiredScore = 300,
            groundColor = new Color(0.96f, 0.44f, 0.71f),
            questions = new List<Question>
            {
                new Question { id=11, text="Synonym for 'happy'?",
                    options=new[]{"Sad","Joyful","Angry","Tired"}, correctIndex=1, subject="language", points=50 },
                new Question { id=12, text="Plural of 'child'?",
                    options=new[]{"Childs","Childes","Children","Childrens"}, correctIndex=2, subject="language", points=50 },
                new Question { id=13, text="Which sentence uses correct grammar?",
                    options=new[]{"Me and him went.","Him and I went.","He and I went.","Me and he went."}, correctIndex=2, subject="language", points=70 },
                new Question { id=14, text="'The wind whispered' is an example of?",
                    options=new[]{"Simile","Metaphor","Personification","Alliteration"}, correctIndex=2, subject="language", points=70 },
                new Question { id=15, text="Antonym of 'ancient'?",
                    options=new[]{"Old","Modern","Historical","Past"}, correctIndex=1, subject="language", points=60 },
            }
        },
        new LevelData {
            id = 4,
            name = "World Explorer",
            subject = "Geography",
            description = "Travel the world and discover amazing geographical facts!",
            gemCount = 5,
            requiredScore = 350,
            groundColor = new Color(0.98f, 0.57f, 0.19f),
            questions = new List<Question>
            {
                new Question { id=16, text="Capital of France?",
                    options=new[]{"London","Berlin","Paris","Rome"}, correctIndex=2, subject="geography", points=50 },
                new Question { id=17, text="Longest river in the world?",
                    options=new[]{"Amazon","Nile","Yangtze","Mississippi"}, correctIndex=1, subject="geography", points=60 },
                new Question { id=18, text="Sahara Desert is in which continent?",
                    options=new[]{"Asia","Australia","South America","Africa"}, correctIndex=3, subject="geography", points=50 },
                new Question { id=19, text="Highest mountain in the world?",
                    options=new[]{"K2","Mont Blanc","Mount Everest","Kilimanjaro"}, correctIndex=2, subject="geography", points=60 },
                new Question { id=20, text="Number of countries in the United Nations?",
                    options=new[]{"152","173","193","213"}, correctIndex=2, subject="geography", points=80 },
            }
        }
    };
}