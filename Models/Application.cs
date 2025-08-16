using System;

namespace JobSeekerPoratal
{
    //status set of names constants
    public enum ApplicationStatus
    {
        Applied,
        Interview,
        Accepted,
        Rejected
    }

    public class Application
    {
        private JobSeeker _applicant;
        private Job _job;
        private ApplicationStatus _status;
        private IApplicationState _state;

        //constractor
        public Application(JobSeeker applicant, Job job)
        {
            _applicant = applicant;
            _job = job;
            _status = ApplicationStatus.Applied;
            _state = new AppliedState(); // match the enum
        }

        //properties
        public JobSeeker Applicant
        {
            get { return _applicant; }
            set { _applicant = value; }
        }
        public Job Job
        {
            get { return _job; }
            set { _job = value; }
        }
        public ApplicationStatus Status
        {
            get { return _status; }
        }

        //method
        public void UpdateStatus(ApplicationStatus newStatus)
        {
            _status = newStatus;
        }
        public void MoveNext()
        {
            _status = _state.Next();

            //update state class based on new status
            if (_status == ApplicationStatus.Interview)
            {
                _state = new InterviewState();
            }
            else if (_status == ApplicationStatus.Accepted)
            {
                _state = null; //end
            }
        }
        
    }
}