using System;


class telefono : maquina , ItomarFotos
{
    public override void Prender()
    {
        Console.WriteLine("Encendido");
    }

    public override void Apagar()
    {
        Console.WriteLine("Apagado");
    }
    public override void EnviarMensaje()
    {
        Console.WriteLine("Enviando Mensaje");
    }

        public void TomarFotos()
    {
        Console.WriteLine("Tomando Fotos");
    }
}