namespace abibant_BMICalculator;

public partial class Recommendation : ContentPage
{
	public Recommendation(string categoryText)
	{
		InitializeComponent();
        CategoryLabel.Text = categoryText;
        RecommendationText.Text = GetHealthRecommendations(categoryText);
    }

    private string GetHealthRecommendations(string category)
    {
        return category switch
        {
            "Underweight" => "- Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains).\n" + "- Incorporate strength training to build muscle mass.\n" + "- Consult a nutritionist if needed.",
            "Normal weight" => "- Maintain a balanced diet with proteins, healthy fats, and fiber.\n" + "- Stay physically active with at least 150 minutes of exercise per week.\n" + "- Keep regular check-ups to monitor overall health.",
            "Overweight" => "- Reduce processed foods and focus on portion control.\n" + "- Engage in regular aerobic exercises (e.g., jogging, swimming) and strength training.\n" + "- Drink plenty of water and track your progress",
            "Obese" => "- Consult a doctor for personalized guidance.\n" + "- Start with low-impact exercises (e.g., walking, cycling).\n" + "- Follow a structured weight-loss meal plan and consider behavioral  therapy for lifestyle changes\n" + "- Avoid sugary drinks and maintain a consistent sleep schedule",
            _ => "No recommendations available."
        };
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void RestartButton_Clicked(object sender, EventArgs e)
    {
        Navigation.PopToRootAsync();
    }
}