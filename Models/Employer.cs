using System;

namespace JobSeekerPoratal
{
    public class Employer : User
    {
        private List<Job> _postedJobs = new List<Job>();

        //constractor
        public Employer(int id, string name, string email, string password)
        : base(id, name, email, password) { }

        //properties
        public List<Job> Job
        {
            get { return _postedJobs; }
            set { _postedJobs = value; }
        }

        //methods
        public override void ViewJobs(List<Job> jobs)
        {
            foreach (Job job in jobs)
            {
                Console.WriteLine(job);
            }
        }
        public void PostJob(Job job)
        {
            _postedJobs.Add(job);
        }
        public void ViewApplications()
        {
            Console.WriteLine("\n--- Applications ---");

            foreach (Job job in _postedJobs)
            {
                Console.WriteLine($"\nFor Job: {job.Title}");

                foreach (Application app in job.Applications)
                {
                    Console.WriteLine($"- {app.Applicant.Email}: {app.Status}");
                }
            }
        }
        
        public void UpdateApplicationStatus()
        {
            Console.Write("Enter Job Title: ");
            string jobTitle = Console.ReadLine();

            Job selectedJob = null;
            foreach (Job job in _postedJobs)
            {
                if (job.Title == jobTitle)
                {
                    selectedJob = job;
                    break;
                }
            }

            if (selectedJob == null)
            {
                Console.WriteLine("[Job not found]");
                return;
            }

            Console.Write("Enter Applicant Email: ");
            string email = Console.ReadLine();

            Application selectedApp = null;
            foreach (Application app in selectedJob.Applications)
            {
                if (app.Applicant.Email == email)
                {
                    selectedApp = app;
                    break;
                }
            }

            if (selectedApp == null)
            {
                Console.WriteLine("[Application not found]");
                return;
            }

            Console.WriteLine("Select New Status:");
            Console.WriteLine("1. Interview");
            Console.WriteLine("2. Accepted");
            Console.WriteLine("3. Rejected");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
                selectedApp.UpdateStatus(ApplicationStatus.Interview);
            else if (choice == "2")
                selectedApp.UpdateStatus(ApplicationStatus.Accepted);
            else if (choice == "3")
                selectedApp.UpdateStatus(ApplicationStatus.Rejected);
            else
                Console.WriteLine("[Invalid choice]");

            Console.WriteLine($"[Status updated to {selectedApp.Status}]");
        }


    }
}