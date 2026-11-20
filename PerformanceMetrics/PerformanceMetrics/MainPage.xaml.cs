namespace PerformanceMetrics
{
    using System.Diagnostics;

    public partial class MainPage : ContentPage
    {
        #region Private Fields

        private readonly Stopwatch stopwatch = new();
        
        private bool isMeasuring;

        #endregion

        #region Constructor

        public MainPage()
        {
            InitializeComponent();
        }

        #endregion

        #region Event Handlers

        private void OnButtonClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.BindingContext is MainPageViewModel viewModel)
            {
                this.isMeasuring = true;
                viewModel.IsActive = true;
                viewModel.TimeTaken = "Loading image...";
                this.stopwatch.Restart();
                switch (button.Text)
                {
                    case "Low Image":
                        this.imageEditor.Source = "dotnet_bot.png";
                        break;
                    case "Medium Image":
                        this.imageEditor.Source = "image.png";
                        break;
                    case "High Image":
                        this.imageEditor.Source = "car.heic";
                        break;
                }
            }
        }

        private void OnImageLoaded(object sender, EventArgs e)
        {
            if (BindingContext is not MainPageViewModel viewModel || !this.isMeasuring)
            {
                return;
            }

            this.stopwatch.Stop();
            viewModel.TimeTaken = $"Time Taken: {stopwatch.Elapsed.TotalMilliseconds:F2} ms";
            viewModel.IsActive = false;
            this.isMeasuring = false;
        }

        #endregion
    }
}