namespace BMICalc;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(WeightEntry.Text, out double w) && double.TryParse(HeightEntry.Text, out double h))
        {
            double bmi = w / Math.Pow(h / 100, 2);
            ResultLabel.Text = $"BMI: {bmi:F1}";

            if (bmi < 18.5) CategoryLabel.Text = "Category: Underweight";
            else if (bmi < 25) CategoryLabel.Text = "Category: Normal";
            else if (bmi < 30) CategoryLabel.Text = "Category: Overweight";
            else CategoryLabel.Text = "Category: Obese";
        }
        else
        {
            DisplayAlert("Error", "Enter valid numbers", "OK");
        }
    }
}