using System;
using System.IO;
using System.Collections.Generic;

namespace JobSeekerPoratal
{
    public static class ApplicationDataBase 
    {
        public static void SaveApplications(List<Application> applications, string fileName = "applications.csv")
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (Application app in applications)
                {
                    string line = $"{app.Job.Title},{app.Applicant.Email},{app.Status}";
                    writer.WriteLine(line);
                }
            }
        }

        public static List<Application> LoadApplications(List<Job> jobs, List<JobSeeker> seekers, string fileName = "applications.csv")
        {
            List<Application> applications = new List<Application>();

            if (!File.Exists(fileName))
                return applications;

            string[] lines = File.ReadAllLines(fileName);

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length != 3)
                    continue;

                string jobTitle = parts[0];
                string seekerEmail = parts[1];
                string statusString = parts[2];

                Job matchedJob = null;
                foreach (Job job in jobs)
                {
                    if (job.Title == jobTitle)
                    {
                        matchedJob = job;
                        break;
                    }
                }

                JobSeeker matchedSeeker = null;
                foreach (JobSeeker seeker in seekers)
                {
                    if (seeker.Email == seekerEmail)
                    {
                        matchedSeeker = seeker;
                        break;
                    }
                }

                if (matchedJob != null && matchedSeeker != null)
                {
                    Application app = new Application(matchedSeeker, matchedJob);

                    // Try to convert status string to enum
                    if (statusString == "Applied")
                        app.UpdateStatus(ApplicationStatus.Applied);
                    else if (statusString == "Interview")
                        app.UpdateStatus(ApplicationStatus.Interview);
                    else if (statusString == "Accepted")
                        app.UpdateStatus(ApplicationStatus.Accepted);
                    else if (statusString == "Rejected")
                        app.UpdateStatus(ApplicationStatus.Rejected);

                    applications.Add(app);
                    matchedJob.ReceiveApplication(app);
                    matchedSeeker.Applications.Add(app);
                }
            }

            return applications;
        }
    }
}