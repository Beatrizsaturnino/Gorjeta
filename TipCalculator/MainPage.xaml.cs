using System;

namespace TipCalculator;

public partial class MainPage : ContentPage
{
    double bill = 0;
    double tipPercentage = 0.15;

    public MainPage()
    {
        InitializeComponent();
    }

    void CalculateTip()
    {
        double tip = bill * tipPercentage;
        double total = bill + tip;

        tipOutput.Text = tip.ToString("F2");
        totalOutput.Text = total.ToString("F2");
        tipPercent.Text = (tipPercentage * 100).ToString("F0") + "%";
    }

    // Slider
    void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        tipPercentage = e.NewValue / 100;
        CalculateTip();
    }

    // Botão 15%
    void OnNormalTip(object sender, EventArgs e)
    {
        tipPercentage = 0.15;
        CalculateTip();
    }

    void OnGenerousTip(object sender, EventArgs e)
    {
        tipPercentage = 0.20;
        CalculateTip();
    }
    void OnRoundDown(object sender, EventArgs e)
    {
        if (double.TryParse(totalOutput.Text, out double total))
        {
            totalOutput.Text = Math.Floor(total).ToString("F2");
        }
    }

    // Arredondar para cima
    void OnRoundUp(object sender, EventArgs e)
    {
        if (double.TryParse(totalOutput.Text, out double total))
        {
            totalOutput.Text = Math.Ceiling(total).ToString("F2");
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        billInput.TextChanged += (s, e) =>
        {
            if (double.TryParse(billInput.Text, out double value))
            {
                bill = value;
                CalculateTip();
            }
        };
    }
}
