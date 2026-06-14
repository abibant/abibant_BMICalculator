namespace abibant_BMICalculator;

public partial class ResultsPage : ContentPage
{
	string category;
    public ResultsPage(float bmi, string category)
	{
		InitializeComponent();
		this.category = category;
        BmiLabel.Text = bmi.ToString();
        BmiCategoryLabel.Text = category;
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void Recommendations_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new Recommendation(category));
    }
}