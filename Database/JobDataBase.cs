using System;
using System.IO;
using System.Collections.Generic;

namespace JobSeekerPoratal
{
    public static class JobDataBase 
    {
        private static string jobFile = "jobs.csv";

        public static void SaveJobs(List<Job> jobs)
        {
            // StreamWriter helps you write lines to a file.
            // using (...) makes sure the file is closed properly after writing.
            using (StreamWriter writer = new StreamWriter(jobFile))
            {
                foreach (Job job in jobs)
                {
                    string line = $"{job.Title},{job.Description},{job.Location},{string.Join(";", job.Tags)},{job.Employer.Name}";
                    writer.WriteLine(line);                                       //converts the tag list into a string
                }
            }
        }
        public static List<Job> LoadJobs(Employer employer)
        {
            List<Job> jobs = new List<Job>();

            if (!File.Exists(jobFile))
            {
                return jobs;
            }

            string[] lines = File.ReadAllLines(jobFile);
            foreach (string line in lines)
            {
                string[] parts = line.Split(','); //turns string back into a list when loading
                if (parts.Length >= 5)
                {
                    string title = parts[0];
                    string description = parts[1];
                    string location = parts[2];
                    List<string> tags = new List<string>(parts[3].Split(','));
                    Job job = new Job(title, description, location, tags, employer);
                    jobs.Add(job);
                }
            }
            return jobs;
        }
    }
}