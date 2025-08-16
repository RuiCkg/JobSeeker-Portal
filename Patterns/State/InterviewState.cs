namespace JobSeekerPoratal
{
    public class InterviewState : IApplicationState
    {
        public ApplicationStatus Next()
        {
            return ApplicationStatus.Accepted;
        }

        public ApplicationStatus Reject()
        {
            return ApplicationStatus.Rejected;
        }
    }
}