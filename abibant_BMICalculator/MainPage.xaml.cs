namespace abibant_BMICalculator
{
    public partial class MainPage : ContentPage
    {
        const string activeColor = "#990000";
        const string passiveColor = "#999";

        bool isMale;
        bool isFemale;
        int heightInInches;
        float weightInPounds;
        float bmi;
        string category;

        public MainPage()
        {
            InitializeComponent();
            isMale = true;
            FrameMale.BorderColor = Color.FromRgba(activeColor);
            isFemale = false;
            FrameFemale.BorderColor = Color.FromRgba(passiveColor);

            heightInInches = (int)SliderHeight.Value; // Default height (50 inches)
            weightInPounds = (float)SliderWeight.Value; // Default weight (90 lbs)
            SliderHeight_ValueChanged(this, new ValueChangedEventArgs(SliderHeight.Value, SliderHeight.Value));
            SliderWeight_ValueChanged(this, new ValueChangedEventArgs(SliderWeight.Value, SliderWeight.Value));
        }

        private float CalculateBMI(float weight, float height)
        {
            bmi = (weight * 703) / (height * height);
            return bmi;
        }

        private string DetermineBMICategory(float bmi)
        {
            if (isMale)
            {
                if (bmi < 18.5f)
                {
                    category = "Underweight";
                    return "Underweight";
                }
                else if (bmi < 25f)
                {
                    category = "Normal weight";
                    return "Normal weight";
                }
                else if (bmi < 30f)
                {
                    category = "Overweight";
                    return "Overweight";
                }
                else
                {
                    category = "Obese";
                    return "Obese";
                }
            }
            else {
                if (bmi < 18f)
                {
                    category = "Underweight";
                    return "Underweight";
                }
                else if (bmi < 24f)
                {
                    category = "Normal weight";
                    return "Normal weight";
                }
                else if (bmi < 29f)
                {
                    category = "Overweight";
                    return "Overweight";
                }
                else
                {
                    category = "Obese";
                    return "Obese";
                }
            }
        }

        private void TapFemale_Tapped(object sender, TappedEventArgs e)
        {
            if (isFemale) return;
            isFemale = true;
            FrameFemale.BorderColor = Color.FromRgba(activeColor);
            isMale=false;
            FrameMale.BorderColor = Color.FromRgba(passiveColor);
        }

        private void TapMale_Tapped(object sender, TappedEventArgs e)
        {
            if (isMale) return;
            isMale = true;
            FrameMale.BorderColor = Color.FromRgba(activeColor);
            isFemale=false;
            FrameFemale.BorderColor = Color.FromRgba(passiveColor);
        }

        private void BtnTap_Clicked(object sender, EventArgs e)
        {
            CalculateBMI(weightInPounds, heightInInches);
            DetermineBMICategory(weightInPounds);
            Navigation.PushAsync(new ResultsPage(bmi, category));
        }

        private void SliderHeight_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            //Determine the new height in feet and inches
            int feet = (int)(e.NewValue / 12);
            int inches = (int)(e.NewValue % 12);

            HeightSliderValue.Text = $"{feet}ft {(inches != 0? $"{inches}in" : "")}";
            SliderHeight.Value = (int)e.NewValue;

            heightInInches = (int)e.NewValue;
        }

        private void SliderWeight_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            WeightSliderValue.Text = $"{e.NewValue:F1}lbs";

            weightInPounds = (float)e.NewValue;
        }
    }
}
