using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Futbolista
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; }

    [Required]
    [MaxLength(100)]
    public string Apellido { get; set; }

    [Required]
    public DateTime FechaNacimiento { get; set; }

    [Required]
    [MaxLength(50)]
    public string Posicion { get; set; }

    [Required]
    [MaxLength(100)]
    public string EquipoActual { get; set; }

    [Required]
    public decimal Altura { get; set; }

    [Required]
    public decimal Peso { get; set; }

    [Required]
    public int NumeroCamiseta { get; set; }

    [Required]
    public int GolesCarrera { get; set; }

    [Required]
    public decimal ValorMercado { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nacionalidad { get; set; }

    public DateTime FechaCreacion { get; set; }

    public Futbolista(string nombre, string apellido, DateTime fechaNacimiento,
                     string posicion, string equipoActual, decimal altura,
                     decimal peso)
    {
        Nombre = nombre;
        Apellido = apellido;
        FechaNacimiento = fechaNacimiento;
        Posicion = posicion;
        EquipoActual = equipoActual;
        Altura = altura;
        Peso = peso;

        NumeroCamiseta = CalcularNumeroCamiseta();
        GolesCarrera = CalcularGolesIniciales();
        ValorMercado = CalcularValorMercado();
        Nacionalidad = "Desconocida";
        FechaCreacion = DateTime.Now;
    }

    public Futbolista() { }

    private int CalcularNumeroCamiseta()
    {
        Random random = new Random();
        return random.Next(1, 99);
    }

    private int CalcularGolesIniciales()
    {
        return Posicion.ToLower() switch
        {
            "delantero" => new Random().Next(50, 200),
            "mediocampista" => new Random().Next(20, 100),
            "defensa" => new Random().Next(5, 50),
            "portero" => new Random().Next(0, 5),
            _ => new Random().Next(10, 100)
        };
    }

    private decimal CalcularValorMercado()
    {
        int edad = DateTime.Now.Year - FechaNacimiento.Year;
        decimal baseValor = edad < 25 ? 30.0m : 15.0m;

        return Posicion.ToLower() switch
        {
            "delantero" => baseValor * 1.5m,
            "mediocampista" => baseValor * 1.2m,
            "defensa" => baseValor * 1.0m,
            "portero" => baseValor * 0.8m,
            _ => baseValor
        };
    }

    public int Edad => DateTime.Now.Year - FechaNacimiento.Year;

    public override string ToString()
    {
        return $"{Id}: {Nombre} {Apellido} ({Posicion}) - {EquipoActual} - {Edad} años";
    }
}
