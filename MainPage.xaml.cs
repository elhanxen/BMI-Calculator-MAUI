namespace BMICalculatorApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(HeightEntry.Text, out double heightCm) &&
            double.TryParse(WeightEntry.Text, out double weightKg) &&
            heightCm > 0)
        {
            double heightM = heightCm / 100;
            double bmi = weightKg / (heightM * heightM);

            ResultLabel.Text = bmi.ToString("F2");
            CategoryLabel.Text = GetBMICategory(bmi);
        }
        else
        {
            ResultLabel.Text = "Invalid input!";
            CategoryLabel.Text = "";
        }
    }

    private string GetBMICategory(double bmi)
    {
        if (bmi < 18.5)
            return "Underweight";
        else if (bmi < 25)
            return "Normal weight";
        else if (bmi < 30)
            return "Overweight";
        else
            return "Obese";
    }
}
