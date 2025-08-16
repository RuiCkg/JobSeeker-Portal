using System;
using System.IO;
using System.Collections.Generic;

namespace JobSeekerPoratal
{
    public static class UserDataBase 
    {
        public static void SaveUsers(List<User> users, string fileName = "users.csv")
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (User user in users)
                {
                    if (user is JobSeeker)
                    {
                        JobSeeker js = (JobSeeker)user;
                        string line = $"JobSeeker,{js.UserID},{js.Name},{js.Email},{js.Password},{js.PreferredLoacation},{string.Join(";", js.PreferredTags)}";
                        writer.WriteLine(line);
                    }
                    else if (user is Employer)
                    {
                        Employer emp = (Employer)user;
                        string line = $"Employer,{emp.UserID},{emp.Name},{emp.Email},{emp.Password}";
                        writer.WriteLine(line);
                    }
                }
            }
        }

        public static List<User> LoadUsers(string fileName = "users.csv")
        {
            List<User> users = new List<User>();

            if (!File.Exists(fileName))
                return users;

            string[] lines = File.ReadAllLines(fileName);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length < 5)
                    continue;

                string userType = parts[0];
                int id = int.Parse(parts[1]);
                string name = parts[2];
                string email = parts[3];
                string password = parts[4];

                if (userType == "JobSeeker" && parts.Length >= 7)
                {
                    string location = parts[5];
                    string[] tagArray = parts[6].Split(';');
                    List<string> preferredTags = new List<string>(tagArray);
                    JobSeeker js = new JobSeeker(id, name, email, password, location);
                    users.Add(js);
                }
                else if (userType == "Employer")
                {
                    Employer emp = new Employer(id, name, email, password);
                    users.Add(emp);
                }
            }

            return users;
        }
    }
}