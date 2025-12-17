using System.Globalization;
using System.Windows.Input;
using Calculator.Commands;

namespace Calculator.ViewModels;

public class CalculatorViewModel : ViewModelBase
{
    private string _display = "0";

    private double _value;
    private string? _operator;
    private bool _isNewEntry = true;

    public string Display
    {
        get => _display;
        private set
        {
            _display = value;
            OnPropertyChanged();
        }
    }
    
    public ICommand InputDigitCommand { get; }
    public ICommand InputOperatorCommand { get; }
    public ICommand CalculateCommand { get; }
    public ICommand ClearCommand { get; }

    public CalculatorViewModel()
    {
        InputDigitCommand = new RelayCommand(InputDigit);
        InputOperatorCommand = new RelayCommand(InputOperator);
        CalculateCommand = new RelayCommand(_ => Calculate());
        ClearCommand = new RelayCommand(_ => Clear());
    }

    private void InputDigit(object? parameter)
    {
        var digit = parameter?.ToString();
        if (digit is null) return;
        if (Display.StartsWith('0') && digit == "0") return;

        if (_isNewEntry)
        {
            Display = digit;
            _isNewEntry = false;
        }
        else
            Display += digit;
    }

    private void InputOperator(object? parameter)
    {
        _operator = parameter?.ToString();
        
        if (Display == "Error") Display = "0";
        
        _value = double.Parse(Display);
        _isNewEntry = true;
    }

    private void Calculate()
    {
        var secondValue = double.Parse(Display);

        Display = _operator switch
        {
            "+" => (_value + secondValue).ToString(CultureInfo.CurrentCulture),
            "-" => (_value - secondValue).ToString(CultureInfo.CurrentCulture),
            "*" => (_value * secondValue).ToString(CultureInfo.CurrentCulture),
            "/" => secondValue != 0
                ? (_value / secondValue).ToString(CultureInfo.CurrentCulture)
                : "Error",
            _ => Display
        };
        
        _isNewEntry = true;
    }

    private void Clear()
    {
        Display = "0";
        _value = 0;
        _operator = null;
        _isNewEntry = true;
    }
}