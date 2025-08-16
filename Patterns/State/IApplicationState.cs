namespace JobSeekerPoratal
{
    public interface IApplicationState
    {
        ApplicationStatus Next();
        ApplicationStatus Reject();
    }
}

//State: Change behaiviour based on state