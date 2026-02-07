namespace BMI_Calculator_MAUI;

public partial class BMICalcPage : ContentPage
{
	public BMICalcPage()
	{
		InitializeComponent();
	}

    string choice = "Male";
    private void TappedMale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Male";
        FrameMale.BorderColor = Color.FromRgba("#0a0e29");
        FrameFemale.BorderColor = Color.FromRgba("#fdfdfd");
    }

    private void TappedFemale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Female";
        FrameFemale.BorderColor = Color.FromRgba("#0a0e29");
        FrameMale.BorderColor = Color.FromRgba("#fdfdfd");
    }

    //private void BtnTap_Clicked(object sender, EventArgs e)
    //{
    //    DisplayAlert("Your choice is:", choice, "Ok");
    //}
}