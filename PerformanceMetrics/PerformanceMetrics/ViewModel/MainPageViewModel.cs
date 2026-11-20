namespace PerformanceMetrics
{
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class MainPageViewModel : INotifyPropertyChanged
    {
        #region Private Fields

        private bool isActive;
        private string timeTaken = "Time Taken: 0 ms";

        #endregion

        #region Public Properties

        public bool IsActive
        {
            get => isActive;
            set
            {
                if (isActive == value)
                {
                    return;
                }

                isActive = value;
                OnPropertyChanged();
            }
        }

        public string TimeTaken
        {
            get => timeTaken;
            set
            {
                if (timeTaken == value)
                {
                    return;
                }

                timeTaken = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Event Handher

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}