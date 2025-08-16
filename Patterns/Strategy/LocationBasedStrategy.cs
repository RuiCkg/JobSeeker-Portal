using System;
using System.Collections.Generic;
using System.Linq;

namespace JobSeekerPoratal
{
    public class LocationBasedStrategy : IRecommendationStrategy
    {
        public List<Job> GetRecommendations(JobSeeker seeker, List<Job> jobs)
        {
            List<Job> recommendJobs = new List<Job>(); //to hold recommended jobs
            foreach (Job job in jobs)
            {
                if (job.Location.Equals(seeker.PreferredLoacation, StringComparison.OrdinalIgnoreCase))
                {
                    recommendJobs.Add(job);
                }
            }
            return recommendJobs;
        }
    }
}
