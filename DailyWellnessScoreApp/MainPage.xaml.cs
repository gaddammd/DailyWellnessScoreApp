namespace DailyWellnessScoreApp
{
    public partial class MainPage : ContentPage
    {
        private string _selectedGender;
        private readonly Color _selectedColor = Color.FromArgb("#007bff");
        private readonly Color _unselectedColor = Color.FromArgb("#e0e0e0");

        public MainPage()
        {
            InitializeComponent();
            _selectedGender = "None";
            UpdateUI();
        }

        private void OnGenderSelected(object sender, TappedEventArgs e)
        {
            // The CommandParameter is a property of the TapGestureRecognizer, not the TappedEventArgs.
            // We cast the sender to access it.
            var tapGestureRecognizer = sender as TapGestureRecognizer;
            if (tapGestureRecognizer != null)
            {
                var gender = (string)tapGestureRecognizer.CommandParameter;
                _selectedGender = gender;
            }

            MaleBorder.Stroke = _unselectedColor;
            FemaleBorder.Stroke = _unselectedColor;

            if (_selectedGender == "Male")
            {
                MaleBorder.Stroke = _selectedColor;
            }
            else if (_selectedGender == "Female")
            {
                FemaleBorder.Stroke = _selectedColor;
            }

            CalculateAndDisplayScore();
        }

        private void OnInputChanged(object sender, ValueChangedEventArgs e)
        {
            CalculateAndDisplayScore();
        }

        private void CalculateAndDisplayScore()
        {
            double sleepHours = SleepHoursSlider.Value;
            double stressLevel = StressLevelSlider.Value;
            double activityMinutes = ActivityMinutesSlider.Value;

            // 1. Formula Calculation
            double rawScore = (sleepHours * 8) - (stressLevel * 5) + (activityMinutes * 0.5);

            // 2. Clamping the Score
            double clampedScore = Math.Max(0, Math.Min(100, rawScore));

            // 3. Rounding
            int finalScore = (int)Math.Round(clampedScore);

            UpdateUI(finalScore);
        }

        private void UpdateUI(int score = 0)
        {
            string status = "Poor";
            string recommendations = "Start by providing your details above to get a personalized recommendation.";
            Color statusColor = Color.FromArgb("#dc3545");

            if (_selectedGender == "None")
            {
                score = 0;
            }
            else
            {
                if (score >= 80)
                {
                    status = "Excellent";
                    statusColor = Color.FromArgb("#28a745");
                    recommendations = _selectedGender == "Male" ?
                        "Maintain routine; include resistance training 2–3× per week; ensure protein intake across meals." :
                        "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.";
                }
                else if (score >= 60)
                {
                    status = "Good";
                    statusColor = Color.FromArgb("#ffc107");
                    recommendations = _selectedGender == "Male" ?
                        "Improve recovery with an earlier bedtime; add 15 min of light cardio or stretching; keep hydration steady." :
                        "Boost energy with a balanced breakfast; add 15 min of walking; focus on iron-rich foods if feeling low.";
                }
                else if (score >= 40)
                {
                    status = "Fair";
                    statusColor = Color.FromArgb("#fd7e14");
                    recommendations = _selectedGender == "Male" ?
                        "Aim for +1 hour of sleep; reduce caffeine after noon; schedule light mobility or an easy walk." :
                        "Increase sleep consistency; reduce evening screen time; include calming routines like meditation or journaling.";
                }
                else
                {
                    status = "Poor";
                    statusColor = Color.FromArgb("#dc3545");
                    recommendations = _selectedGender == "Male" ?
                        "Rest today; avoid strenuous workouts; focus on hydration and 20–30 min of gentle walking." :
                        "Prioritize rest and self-care; consider a short nap if possible; gentle yoga/stretching only.";
                }
            }

            WellnessScoreLabel.Text = score.ToString();
            StatusLabel.Text = status;
            StatusLabel.TextColor = statusColor;
            RecommendationsLabel.Text = recommendations;
        }
    }

}
