using System.Collections.Generic;

namespace JobSeekerPoratal
{
    public interface IRecommendationStrategy
    {
        List<Job> GetRecommendations(JobSeeker seeker, List<Job> jobs);
    }
}




// Strategy Pattern allows you to define a family of algorithms (or behaviors), put them into separate classes, and make them interchangeable.

