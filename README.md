# Windows Forms Calculator

A calculator application built using **C# and .NET (Windows Forms)** in Visual Studio.

## Features

- Number buttons 0–9 and 00
- Addition, subtraction, multiplication, and division
- Decimal point support
- Percentage (%) button
- Backspace (⌫) button to delete the last digit
- Clear (AC) button to reset the calculator
- Equals (=) button that displays the full expression and result
- Continue calculating using the previous result
- Chained operations (for example, 5 + 3 + 2)
- Error messages for division by zero and very large numbers
- Uses the `decimal` data type for accurate results

## Concepts Used

- Windows Forms controls (Buttons and TextBox)
- Event handling (Click events)
- Methods and variables
- `switch` statement and `if/else` conditions
- Exception handling (`try/catch`)
- `decimal.TryParse()` for safe input conversion

## Requirements

- Windows (Windows Forms runs only on Windows)
- Visual Studio with the ".NET desktop development" workload
- .NET 10 SDK

## How to Run

1. Clone the repository:

```
git clone https://github.com/tejaswimr07/CalculatorForm.git
```

2. Open `CalculatorForm.slnx` in Visual Studio.
3. Press **F5** to run the application.

## Screenshots

### Calculator Interface

![Calculator Interface](Screenshots/Calculator.png)

### Calculation Example

![Calculation Example](Screenshots/Calculation.png)

## Future Improvements

- Keyboard support
- Calculation history
- Memory buttons (M+, M-)
