using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRectanguloApp.Models;

namespace AreaRectanguloApp.ViewModels;

public partial class AreaRectanguloViewModel : ObservableObject
{
    [ObservableProperty]
    private double baseRectangulo;

    [ObservableProperty]
    private double altura;

    [ObservableProperty]
    private double resultado;

    [ObservableProperty]
    private string mensaje = "";

    [RelayCommand]
    private void CalcularArea()
    {
        if (BaseRectangulo <= 0 || Altura <= 0)
        {
            Mensaje = "Ingrese valores mayores que cero.";
            Resultado = 0;
            return;
        }

        Rectangulo rectangulo = new Rectangulo
        {
            Base = BaseRectangulo,
            Altura = Altura
        };

        rectangulo.Area = rectangulo.Base * rectangulo.Altura;

        Resultado = rectangulo.Area;
        Mensaje = $"El área del rectángulo es: {Resultado}";
    }

    [RelayCommand]
    private void Limpiar()
    {
        BaseRectangulo = 0;
        Altura = 0;
        Resultado = 0;
        Mensaje = "";
    }
}