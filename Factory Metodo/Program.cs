using System;
// evita la redundancia de elementos similares mediante la creación de objetos a través de una interfaz común.
public interface Inotificacion
{
    void Enviar(string mensaje);
}

public class NotiificacionEmail : Inotificacion
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando Email : {mensaje}");
    }
}
public class NotificacionSMS : Inotificacion
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando SMS : {mensaje}");
    }
}

public static class NotificacionFactory
{
    public static Inotificacion CrearNotificacion(string tipo)
    {
        switch (tipo.ToLower())
        {
            case "email":
                return new NotiificacionEmail();
            case "sms":
                return new NotificacionSMS();
            default:
                throw new ArgumentException("Tipo de notificación no soportado");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese tipo de notificacion (email/sms)");

        string tipo = Console.ReadLine();

        Inotificacion notificacion = NotificacionFactory.CrearNotificacion(tipo);
        notificacion.Enviar("Este es un mensaje de prueba.");
    }
}