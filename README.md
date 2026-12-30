# Puente · PS3 a PS4

Aplicación para Windows x64 que lee un mando por XInput o DirectInput y crea un DualShock 4 virtual. La vista en vivo muestra los sticks, la cruceta, los botones y los gatillos antes de activar la emulación.

![Vista del mando con entradas simuladas](Mando.png)

## Inicio rápido

1. Instala [.NET Desktop Runtime 8 x64](https://dotnet.microsoft.com/download/dotnet/8.0) y descarga el ZIP de [la última versión](https://github.com/NejiGons/puente-ps3-ps4/releases/latest). Extrae todos sus archivos juntos.
2. Conecta el mando con un cable mini-USB de datos. Para el DualShock 3 original se probó [DsHidMini](https://github.com/nefarius/DsHidMini/releases) 3.28 en modo XInput. Su instalador requiere .NET Desktop Runtime 10. Para un genérico, prueba primero DirectInput con el controlador de Windows.
3. Abre Puente.exe y pulsa **Buscar mandos**. Comprueba la respuesta en pantalla. Si aparecen dos entradas del mismo mando, prueba XInput primero. En DirectInput, **Asignación** permite cambiar y guardar los botones y ejes.
4. Para crear la salida virtual, instala [ViGEmBus 1.22](https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0). Este controlador [ya no recibe mantenimiento](https://docs.nefarius.at/projects/ViGEm/End-of-Life/).
5. Pulsa **Activar PS4** y abre el juego. Selecciona **Wireless Controller** si el juego lo permite. Mantén Puente abierto. Buscar mandos o cerrar la aplicación desconecta la salida virtual.

## Compatibilidad

Se probó por USB un original con DsHidMini y un genérico con el controlador de Windows. Algunos genéricos comparten el identificador del original y pueden dejar de responder tras instalar DsHidMini. No se ha verificado esa combinación ni la conexión inalámbrica. Para Bluetooth consulta [BthPS3](https://docs.nefarius.at/projects/BthPS3/).

La aplicación admite un mando por sesión. Los gatillos de DirectInput son digitales. No transmite vibración, giroscopio ni gestos táctiles. Algunos juegos detectan a la vez el mando físico y el virtual.

## Compilar en Windows con .NET SDK 8

~~~powershell
dotnet publish Puente.csproj -c Release -o dist
~~~

El ejecutable se genera en la carpeta dist. Los perfiles locales se guardan en %LOCALAPPDATA%\PuentePS4.
