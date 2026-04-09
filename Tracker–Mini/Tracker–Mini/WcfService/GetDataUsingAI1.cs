using System;
using System.Collections.Generic;
using Model;
using ViewModel;

namespace WcfService
{
    public static class GetDataUsingAI1
    {

        #region // ================= USERS =================
     static   List<User> users = new List<User>
{
    new User { Username="john.smith", Email="john.smith@example.com", Password="A9bC2d", Birthdate=new DateTime(1992,5,14)},
    new User { Username="emma.johnson", Email="emma.johnson@example.com", Password="X7Pq9a", Birthdate=new DateTime(1996,8,3)},
    new User { Username="michael.brown", Email="michael.brown@example.com", Password="M4aZ8k", Birthdate=new DateTime(1989,2,21)},
    new User { Username="olivia.davis", Email="olivia.davis@example.com", Password="Qe9R3T", Birthdate=new DateTime(1998,11,9)},
    new User { Username="daniel.miller", Email="daniel.miller@example.com", Password="D8Lk2A", Birthdate=new DateTime(1991,4,30)},
    new User { Username="sophia.wilson", Email="sophia.wilson@example.com", Password="W7xP9Q", Birthdate=new DateTime(1997,6,17)},
    new User { Username="james.moore", Email="james.moore@example.com", Password="J5R9aB", Birthdate=new DateTime(1988,9,12)},
    new User { Username="ava.taylor", Email="ava.taylor@example.com", Password="T3Z8kA", Birthdate=new DateTime(2000,1,25)},
    new User { Username="william.anderson", Email="william.anderson@example.com", Password="W9Pq2L", Birthdate=new DateTime(1993,7,6)},
    new User { Username="isabella.thomas", Email="isabella.thomas@example.com", Password="I6A8Zk", Birthdate=new DateTime(1999,10,18)},

    new User { Username="alex.jackson", Email="alex.jackson@example.com", Password="A7Q9bC", Birthdate=new DateTime(1990,12,1)},
    new User { Username="mia.white", Email="mia.white@example.com", Password="MZ8a9Q", Birthdate=new DateTime(1995,3,8)},
    new User { Username="ethan.harris", Email="ethan.harris@example.com", Password="E4Rk9A", Birthdate=new DateTime(1994,6,26)},
    new User { Username="amelia.martin", Email="amelia.martin@example.com", Password="A8LZ2Q", Birthdate=new DateTime(1998,2,14)},
    new User { Username="logan.thompson", Email="logan.thompson@example.com", Password="L9PqA7", Birthdate=new DateTime(1991,8,19)},
    new User { Username="lucas.garcia", Email="lucas.garcia@example.com", Password="L4Z8Qa", Birthdate=new DateTime(1993,9,5)},
    new User { Username="charlotte.martinez", Email="charlotte.martinez@example.com", Password="C9R2Ak", Birthdate=new DateTime(1997,11,11)},
    new User { Username="henry.robinson", Email="henry.robinson@example.com", Password="H7A9LQ", Birthdate=new DateTime(1987,1,20)},
    new User { Username="ella.clark", Email="ella.clark@example.com", Password="E2Z8Qa", Birthdate=new DateTime(2001,4,7)},
    new User { Username="sebastian.rodriguez", Email="sebastian.rodriguez@example.com", Password="S9P4aQ", Birthdate=new DateTime(1992,6,13)},

    new User { Username="jack.lewis", Email="jack.lewis@example.com", Password="J8ZQa4", Birthdate=new DateTime(1989,10,2)},
    new User { Username="grace.lee", Email="grace.lee@example.com", Password="G9A4ZQ", Birthdate=new DateTime(1996,12,19)},
    new User { Username="noah.walker", Email="noah.walker@example.com", Password="N2A9Zk", Birthdate=new DateTime(1995,3,23)},
    new User { Username="lily.hall", Email="lily.hall@example.com", Password="L8P9Qa", Birthdate=new DateTime(1999,5,30)},
    new User { Username="samuel.allen", Email="samuel.allen@example.com", Password="S9Z2Ak", Birthdate=new DateTime(1988,7,14)},
    new User { Username="chloe.young", Email="chloe.young@example.com", Password="C8A9ZQ", Birthdate=new DateTime(2000,9,9)},
    new User { Username="david.king", Email="david.king@example.com", Password="D9A2Zk", Birthdate=new DateTime(1991,11,27)},
    new User { Username="zoe.wright", Email="zoe.wright@example.com", Password="Z8A9Qk", Birthdate=new DateTime(1998,2,3)},
    new User { Username="joseph.lopez", Email="joseph.lopez@example.com", Password="J9A4Zk", Birthdate=new DateTime(1993,6,18)},
    new User { Username="nora.hill", Email="nora.hill@example.com", Password="N8A9ZQ", Birthdate=new DateTime(1997,8,12)},

    new User { Username="leo.scott", Email="leo.scott@example.com", Password="L9Z8AQ", Birthdate=new DateTime(1990,4,1)},
    new User { Username="hannah.green", Email="hannah.green@example.com", Password="H8A9ZQ", Birthdate=new DateTime(1996,1,16)},
    new User { Username="aaron.adams", Email="aaron.adams@example.com", Password="A9Z2Qk", Birthdate=new DateTime(1989,5,6)},
    new User { Username="stella.baker", Email="stella.baker@example.com", Password="S8A9ZQ", Birthdate=new DateTime(2000,10,22)},
    new User { Username="owen.gonzalez", Email="owen.gonzalez@example.com", Password="O9A2Zk", Birthdate=new DateTime(1992,7,9)},
    new User { Username="victoria.nelson", Email="victoria.nelson@example.com", Password="V8Z9AQ", Birthdate=new DateTime(1998,12,4)},
    new User { Username="isaac.carter", Email="isaac.carter@example.com", Password="I9A8ZQ", Birthdate=new DateTime(1991,2,28)},
    new User { Username="penelope.mitchell", Email="penelope.mitchell@example.com", Password="P8A9ZQ", Birthdate=new DateTime(1997,6,6)},
    new User { Username="julian.perez", Email="julian.perez@example.com", Password="J9Z8AQ", Birthdate=new DateTime(1993,9,15)},
    new User { Username="audrey.roberts", Email="audrey.roberts@example.com", Password="A8Z9Qk", Birthdate=new DateTime(1999,11,29)},

    new User { Username="caleb.turner", Email="caleb.turner@example.com", Password="C9Z8AQ", Birthdate=new DateTime(1990,3,10)},
    new User { Username="leah.phillips", Email="leah.phillips@example.com", Password="L8A9ZQ", Birthdate=new DateTime(1996,5,21)},
    new User { Username="nathan.campbell", Email="nathan.campbell@example.com", Password="N9Z8AQ", Birthdate=new DateTime(1988,8,18)},
    new User { Username="violet.parker", Email="violet.parker@example.com", Password="V8A9ZQ", Birthdate=new DateTime(2001,1,7)},
    new User { Username="ryan.evans", Email="ryan.evans@example.com", Password="R9Z8AQ", Birthdate=new DateTime(1992,4,26)},
    new User { Username="bella.edwards", Email="bella.edwards@example.com", Password="B8A9ZQ", Birthdate=new DateTime(1997,7,13)},
    new User { Username="adam.collins", Email="adam.collins@example.com", Password="A9Z8AQ", Birthdate=new DateTime(1989,12,31)},
    new User { Username="lucy.stewart", Email="lucy.stewart@example.com", Password="L8A9ZQ", Birthdate=new DateTime(1998,2,20)},
    new User { Username="thomas.sanchez", Email="thomas.sanchez@example.com", Password="T9Z8AQ", Birthdate=new DateTime(1991,6,2)},
    new User { Username="maya.morris", Email="maya.morris@example.com", Password="M8A9ZQ", Birthdate=new DateTime(1999,9,24)}
};

        public static void AddHundredUsers()
        {
            UserManager userManager = new UserManager();

            for (int i = 0; i < users.Count; i++)
            {

                userManager.Insert(users[i]);
            }
        }
        #endregion
        // ================= HABIT TYPES =================

        private static readonly List<string> SampleHabitTypes = new List<string>
        {
            "Fitness", "Nutrition", "Productivity", "Mindfulness", "Learning",
            "Creativity", "Social", "Health", "Finance", "Sleep"
        };

        public static void AddHundredHabitTypes()
        {
            HabitTypeManager manager = new HabitTypeManager();

            for (int i = 0; i < 100; i++)
            {
                HabitType type = new HabitType
                {
                    Name = SampleHabitTypes[i % SampleHabitTypes.Count] + " " + (i + 1)
                };

                manager.Insert(type);
            }
        }

        // ================= HABITS =================

        private static readonly Dictionary<string, List<(string Title, string Desc)>> HabitTemplates =
            new Dictionary<string, List<(string, string)>>()
        {
            { "Fitness", new List<(string, string)>
                {
                    ("Morning Run", "Run for 30 minutes."),
                    ("Workout", "Home workout session."),
                    ("Stretching", "Stretch for 10 minutes.")
                }
            },
            { "Nutrition", new List<(string, string)>
                {
                    ("Drink Water", "Drink 2L water."),
                    ("Healthy Meal", "Eat healthy food."),
                    ("No Sugar", "Avoid sugar today.")
                }
            },
            { "Productivity", new List<(string, string)>
                {
                    ("To-Do List", "Write daily tasks."),
                    ("Pomodoro", "Work in Pomodoro cycles."),
                    ("Inbox Zero", "Clear email inbox.")
                }
            }
        };

        public static void AddHundredHabits()
        {
            HabitManager habitManager = new HabitManager();
            HabitTypeManager typeManager = new HabitTypeManager();
            Random random = new Random();
            var types = typeManager.SelectAll();
            if (types.Count == 0) return;

            int created = 0;

            while (created < 100)
            {
                var type = types[random.Next(types.Count)];
                string baseName = type.Name.Split(' ')[0];

                if (!HabitTemplates.ContainsKey(baseName))
                    continue;

                var template = HabitTemplates[baseName][random.Next(HabitTemplates[baseName].Count)];

                Habits habit = new Habits
                {
                    Title = template.Title + " " + (created + 1),
                    Desc = template.Desc,
                    Type = type
                };

                habitManager.Insert(habit);
                created++;
            }
        }
    }
}


