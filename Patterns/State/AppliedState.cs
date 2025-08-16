namespace JobSeekerPoratal
{
    public class AppliedState : IApplicationState
    {
        public ApplicationStatus Next()
        {
            return ApplicationStatus.Interview;
        }

        public ApplicationStatus Reject()
        {
            return ApplicationStatus.Rejected;
        }
    }
}