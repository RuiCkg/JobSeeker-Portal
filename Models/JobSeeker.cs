using System;

namespace JobSeekerPoratal
{
    public class JobSeeker : User
    {
        //fields
        private List<Application> _application = new List<Application>();
        private string _preferredLocation;
        private List<string> _preferredTags = new List<string>();

        //constractor
        public JobSeeker(int id, string name, string email, string password,
                string preferredLoacation)
                : base(id, name, email, password)
                {
                    _preferredLocation = preferredLoacation;
                    _preferredTags = new List<string>();
                }

        //properties
        public List<Application> Applications
        {
            get {return _application;}
            set {_application = value;}
        }

        //preferred location
        public string PreferredLoacation
        {
            get { return _preferredLocation; }
            set { _preferredLocation = value; }
        }
        //preferred tags
        public List<string> PreferredTags
        {
            get { return _preferredTags; }
            set{ _preferredTags = value; }
        }

        //methods
        public override void ViewJobs(List<Job> jobs)
        {
            foreach (Job job in jobs)
            {
                Console.WriteLine(job);
            }
        }
        public void ApplyJob(Job job)
        {
            Application application = new Application(this, job); //this is the current jobseeker who want to apply
            _application.Add(application);
            job.ReceiveApplication(application);
        }

    }
}