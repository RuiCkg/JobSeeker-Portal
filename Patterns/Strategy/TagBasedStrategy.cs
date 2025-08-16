using System;

namespace JobSeekerPoratal
{
    public class TagBasedStrategy : IRecommendationStrategy
    {
        public List<Job> GetRecommendations(JobSeeker seeker, List<Job> jobs)
        {
            List<Job> recommendedJobs = new List<Job>();

            foreach (Job job in jobs)
            {
                foreach (string tags in seeker.PreferredTags)
                {
                    if (job.Tags.Contains(tags))
                    {
                        recommendedJobs.Add(job);
                        break; // Avoid duplicates if multiple tags match
                    }
                }
            }
            return recommendedJobs;
        }
    }
}