using System;

namespace JobSeekerPoratal
{
    public class JobPortalManager
    {
        //Singleton instance only one instance allowed
        private static JobPortalManager _instance;


        //Data Storage
        private List<User> _users = new List<User>();
        private List<Job> _jobs = new List<Job>();
        private IRecommendationStrategy _recommendationStrategy = new LocationBasedStrategy(); // default


        //private constractor
        private JobPortalManager() { }

        //Accessor
        public static JobPortalManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new JobPortalManager();
                }
                return _instance;
            }
        }

        //Add users and jobs
        public void RegisterUser(User user)
        {
            _users.Add(user);
        }
        public void AddJob(Job job)
        {
            _jobs.Add(job);
        }
        public User LogIn(string email, string password)
        {
            foreach (User user in _users)
            {
                if (user.Email == email && user.Authentication(password))
                {
                    return user;
                }
            }
            return null;
        }
        public List<Job> GetAllJobs()
        {
            return _jobs;
        }
        public List<User> GetAllUsers()
        {
            return _users;
        }

        public void SetRecommendationStrategy(IRecommendationStrategy strategy)
        {
            _recommendationStrategy = strategy;
        }

        public List<Job> RecommendJobs(JobSeeker seeker)
        {
            return _recommendationStrategy.GetRecommendations(seeker, _jobs);
        }


    }
}