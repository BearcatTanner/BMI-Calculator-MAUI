using Microsoft.Maui.Animations;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Threading;

namespace BMI_Calculator_MAUI;

public partial class BMICalcPage : ContentPage
{
	public BMICalcPage()
	{
		InitializeComponent();
	}

    string choice = "";
    private void TappedMale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Male";
        FrameMale.BorderColor = Color.FromRgba("#0a0e29");
        FrameFemale.BorderColor = Color.FromRgba("#fdfdfd");
        CalculateBMI.BackgroundColor = Color.FromRgba("#8bcaff");
    }

    private void TappedFemale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Female";
        FrameFemale.BorderColor = Color.FromRgba("#0a0e29");
        FrameMale.BorderColor = Color.FromRgba("#fdfdfd");
        CalculateBMI.BackgroundColor = Color.FromRgba("#ff94d4");

    }

    private void CalculateBMI_Clicked(object sender, EventArgs e)
    {
        if (choice == "")
        {
            DisplayAlert("Unselected Gender", "Please select a gender", "OK");
        }
        else
        {
            int BMI = (Convert.ToInt32(LblWeight.Text) * 703) / (Convert.ToInt32(LblHeight.Text)* Convert.ToInt32(LblHeight.Text));
            if (choice== "Male")
            {
                if (BMI < 18.5)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:"+choice+ "\r\nBMI: "+ BMI + "\r\nHealth Status: " + "Underweight" + 
                        "\r\nRecomendations: \r\n    -Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains). " +
                        "Incorporate strength training to build muscle mass. \r\n   -Consult a nutritionist if needed.", "OK");
                }
                else if (BMI >= 18.5 && BMI < 25)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Normal weight" +
                        "\r\nRecomendations: \r\n    -Maintain a balanced diet with proteins, healthy fats, and fiber. Stay " +
                        "physically active with at least 150 minutes of exercise per week." +
                        "\r\n   -Keep regular check-ups to monitor overall health.", "OK"); 
                }
                else if (BMI >= 25 && BMI < 30)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Overweight" +
                        "\r\nRecomendations: \r\n    -Reduce processed foods and focus on portion control. Engage in regular " +
                        "aerobic exercises(e.g., jogging, swimming) and strength training.\r\n  -Drink " +
                        "plenty of water and track your progress.", "OK");
                }
                else if (BMI >= 30)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Obese" +
                        "\r\nRecomendations: \r\n   Consult a doctor for personalized guidance. Start with low-impact " +
                        "exercises(e.g., walking, cycling).\r\n    -Follow a structured weight - loss meal " +
                        "plan and consider behavioral therapy for lifestyle changes. Avoid sugary " +
                        "drinks and maintain a consistent sleep schedule.", "OK");
                }
            }
            else if (choice == "Female")
            {
                if (BMI < 18)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Underweight" +
                        "\r\nRecomendations: \r\n    -Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains). " +
                        "Incorporate strength training to build muscle mass. \r\n   -Consult a nutritionist if needed.", "OK");
                }
                else if (BMI >= 18 && BMI < 24)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Normal weight" +
                        "\r\nRecomendations: \r\n    -Maintain a balanced diet with proteins, healthy fats, and fiber. Stay " +
                        "physically active with at least 150 minutes of exercise per week." +
                        "\r\n   -Keep regular check-ups to monitor overall health.", "OK");
                }
                else if (BMI >= 24 && BMI < 29)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Overweight" +
                        "\r\nRecomendations: \r\n    -Reduce processed foods and focus on portion control. Engage in regular " +
                        "aerobic exercises(e.g., jogging, swimming) and strength training.\r\n  -Drink " +
                        "plenty of water and track your progress.", "OK");
                }
                else if (BMI >= 29)
                {
                    DisplayAlert("Your calculated BMI results are:", "Gender:" + choice + "\r\nBMI: " + BMI + "\r\nHealth Status: " + "Obese" +
                        "\r\nRecomendations: \r\n   Consult a doctor for personalized guidance. Start with low-impact " +
                        "exercises(e.g., walking, cycling).\r\n    -Follow a structured weight - loss meal " +
                        "plan and consider behavioral therapy for lifestyle changes. Avoid sugary " +
                        "drinks and maintain a consistent sleep schedule.", "OK");
                }
            }
        }
    }



    //private void BtnTap_Clicked(object sender, EventArgs e)
    //{
    //    DisplayAlert("Your choice is:", choice, "Ok");
    //}
}