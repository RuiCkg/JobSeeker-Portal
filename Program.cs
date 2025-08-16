using System;
using System.Collections.Generic;

namespace JobSeekerPoratal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n=============== Welcome to RC Job Portal ===============");

            JobPortalManager manager = JobPortalManager.Instance;
            List<JobSeeker> jobSeekers = new List<JobSeeker>();
            User currentUser = null;

            //Load data
            List<User> loadedUsers = UserDataBase.LoadUsers();
            foreach (User user in loadedUsers)
            {
                manager.RegisterUser(user);
                if (user is JobSeeker)
                {
                    jobSeekers.Add((JobSeeker)user);
                }
            }

            List<Job> loadedJobs = new List<Job>();
            foreach (User user in loadedUsers)
            {
                if (user is Employer emp)
                {
                    List<Job> jobs = JobDataBase.LoadJobs(emp);
                    foreach (Job job in jobs)
                    {
                        emp.PostJob(job);
                        manager.AddJob(job);
                        loadedJobs.Add(job);
                    }
                }
            }

            List<Application> loadedApps = ApplicationDataBase.LoadApplications(manager.GetAllJobs(), jobSeekers);

            while (true)
            {
                Console.WriteLine("\n=========================================================");
                if (currentUser == null)
                {
                    Console.WriteLine("0. Register");
                    Console.WriteLine("1. Login");
                    Console.WriteLine("9. Exit");
                }
                else
                {
                    Console.WriteLine($"Logged in as: {currentUser.Name} ({currentUser.GetType().Name})"); //retrun runtime type of instance

                    if (currentUser is JobSeeker)
                    {
                        Console.WriteLine("2. View All Jobs");
                        Console.WriteLine("3. Recommend Jobs by Location");
                        Console.WriteLine("4. Recommend Jobs by Tags");
                        Console.WriteLine("5. Apply to a Job by Title");
                        Console.WriteLine("6. View My Applications");
                    }
                    else if (currentUser is Employer)
                    {
                        Console.WriteLine("2. Post a New Job");
                        Console.WriteLine("3. View My Jobs");
                        Console.WriteLine("4. View Applications for My Jobs");
                        Console.WriteLine("5. Update Application Status");
                    }

                    Console.WriteLine("7. Logout");
                    Console.WriteLine("8. Save & Exit");
                }

                Console.Write("\nSelect option: ");
                string input = Console.ReadLine();

                //Register
                if (input == "0")
                {
                    Console.Write("Register as (1 = JobSeeker, 2 = Employer): ");
                    string type = Console.ReadLine();

                    Console.Write("Enter ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Enter Password: ");
                    string password = Console.ReadLine();

                    //JobSeeker
                    if (type == "1")
                    {
                        Console.Write("Preferred Location: ");
                        string location = Console.ReadLine();

                        Console.Write("Preferred Tags (comma-separated): ");
                        string[] tags = Console.ReadLine().Split(',');

                        JobSeeker js = new JobSeeker(id, name, email, password, location);
                        foreach (string tag in tags)
                            js.PreferredTags.Add(tag.Trim());

                        manager.RegisterUser(js);
                        jobSeekers.Add(js);
                        Console.WriteLine("[JobSeeker registered]");
                    }
                    //Employer
                    else if (type == "2")
                    {
                        Employer emp = new Employer(id, name, email, password);
                        manager.RegisterUser(emp);
                        Console.WriteLine("[Employer registered]");
                    }
                
                //Login
                }
                else if (input == "1")
                {
                    Console.Write("Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Password: ");
                    string password = Console.ReadLine();

                    User user = manager.LogIn(email, password);
                    if (user != null)
                    {
                        currentUser = user;
                        Console.WriteLine("[Login successful]");
                    }
                    else
                    {
                        Console.WriteLine("[Login failed]");
                    }
                }

                //JobSeeker: View Jobs
                else if (input == "2" && currentUser is JobSeeker js)
                {
                    js.ViewJobs(manager.GetAllJobs());
                }
                //Employer: Post a new job
                else if (input == "2" && currentUser is Employer emp)
                {
                    Console.Write("Enter Job Title: ");
                    string title = Console.ReadLine();
                    Console.Write("Enter Description: ");
                    string desc = Console.ReadLine();
                    Console.Write("Enter Location: ");
                    string location = Console.ReadLine();
                    Console.Write("Enter Tags (comma-separated): ");
                    List<string> tags = new List<string>(Console.ReadLine().Split(','));

                    Job job = new Job(title, desc, location, tags, emp);
                    emp.PostJob(job);
                    manager.AddJob(job);
                    Console.WriteLine("[Job posted]");
                }
                //JobSeeker: Recommend jobs by location
                else if (input == "3" && currentUser is JobSeeker js2)
                {
                    manager.SetRecommendationStrategy(new LocationBasedStrategy());
                    js2.ViewJobs(manager.RecommendJobs(js2));
                }
                //Employer: View jobs
                else if (input == "3" && currentUser is Employer emp2)
                {
                    Console.WriteLine("\n--- My Posted Jobs ---");
                    foreach (Job job in emp2.Job)
                        Console.WriteLine(job);
                }
                //JobSeeker: Recommend jobs by tags
                else if (input == "4" && currentUser is JobSeeker js3)
                {
                    manager.SetRecommendationStrategy(new TagBasedStrategy());
                    js3.ViewJobs(manager.RecommendJobs(js3));
                }
                //Employer: View applications
                else if (input == "4" && currentUser is Employer emp3)
                {
                    emp3.ViewApplications();
                }
                //JobSeeker: Apply to jobs
                else if (input == "5" && currentUser is JobSeeker js4)
                {
                    Console.Write("Enter job title to apply: ");
                    string title = Console.ReadLine();
                    bool applied = false;
                    foreach (Job job in manager.GetAllJobs())
                    {
                        if (job.Title == title)
                        {
                            js4.ApplyJob(job);
                            Console.WriteLine("[Applied successfully]");
                            applied = true;
                            break;
                        }
                    }
                    if (!applied) Console.WriteLine("[Job not found]");
                }
                //Employer: Update status
                else if (input == "5" && currentUser is Employer emp4)
                {
                    emp4.UpdateApplicationStatus();
                }
                //JobSeeker: View applications
                else if (input == "6" && currentUser is JobSeeker js5)
                {
                    Console.WriteLine("\n--- My Applications ---");
                    foreach (Application app in js5.Applications)
                        Console.WriteLine($"Job: {app.Job.Title}, Status: {app.Status}");
                }
                //Logout
                else if (input == "7")
                {
                    currentUser = null;
                    Console.WriteLine("[Logged out]");
                }
                //Save & Exit
                else if (input == "8")
                {
                    List<Application> allApps = new List<Application>();
                    foreach (Job job in manager.GetAllJobs())
                    {
                        foreach (Application app in job.Applications)
                        {
                            allApps.Add(app);
                        }
                    }

                    UserDataBase.SaveUsers(manager.GetAllUsers());
                    JobDataBase.SaveJobs(manager.GetAllJobs());
                    ApplicationDataBase.SaveApplications(allApps);

                    Console.WriteLine("[Data saved. Goodbye!]");
                    break;
                }
                //Exit
                else if (input == "9")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("[Invalid option]");
                }
            }
        }
    }
}

