# Puente · PS3 a PS4

Aplicación para Windows x64 que lee un mando por XInput o DirectInput y crea un DualShock 4 virtual. La vista en vivo muestra los sticks, la cruceta, los botones y los gatillos antes de activar la emulación.

![Vista del mando con entradas simuladas](Mando.png)

## Instalar en Windows 10 u 11 de 64 bits

[Descargar Puente Setup 0.3.1 para Windows x64](https://github.com/NejiGons/puente-ps3-ps4/releases/download/v0.3.1/Puente-Setup-0.3.1-x64.exe)

1. Cierra Puente, desconecta el mando y ejecuta el instalador. El asistente incluye los componentes para instalar sin conexión. El ejecutable de Puente no tiene firma digital. Windows puede mostrar una advertencia de editor desconocido. Compara el SHA-256 con el publicado en la versión antes de ejecutarlo.
2. **Mando genérico**. Deja sin marcar las opciones de DualShock 3 y Bluetooth para probar el controlador de Windows. Si el fabricante proporciona su propio controlador, sigue sus instrucciones.
3. **DualShock 3 original**. Marca la opción de USB para instalar DsHidMini. Si vas a usar un adaptador Bluetooth compatible, marca también BthPS3. El emparejamiento puede cambiar y puede hacer falta reiniciar.
4. Completa los asistentes de los componentes que falten y acepta los avisos de administrador de los proveedores que reconozcas. Si aparece el asistente de ViGEmBus, termina la instalación y ciérralo.
5. Conecta el mando por USB, pulsa PS y abre Puente desde Inicio. Selecciona **Buscar mandos**. Si aparece dos veces, prueba XInput primero. En DirectInput puedes ajustar los botones en **Asignación**.
6. Para jugar, pulsa **Activar PS4** y abre el juego. Selecciona **Wireless Controller** si el juego lo permite. Deja Puente abierto. Buscar mandos o cerrar Puente desconecta la salida virtual.

El instalador 0.3.1 incluye la aplicación 0.3, .NET Desktop 8.0.34, .NET Desktop 10.0.16, ViGEmBus 1.22, DsHidMini 3.28 y BthPS3 3.3.1. ViGEmBus [ya no recibe mantenimiento](https://docs.nefarius.at/projects/ViGEm/End-of-Life/). Para cambiar de perfil, vuelve a ejecutar el asistente. Desmarcar una opción no elimina controladores instalados. Desinstalar Puente desde Configuración conserva los perfiles, los componentes .NET y los controladores compartidos.

También puedes [descargar el ZIP portable](https://github.com/NejiGons/puente-ps3-ps4/releases/download/v0.3.0/Puente-0.3.0-win-x64.zip) si ya tienes las dependencias.

## Compatibilidad

Se probó por USB un original con DsHidMini y un genérico con el controlador de Windows. Algunos genéricos comparten el identificador del original y pueden dejar de responder tras instalar DsHidMini. No se ha verificado esa combinación ni la conexión inalámbrica. Para Bluetooth consulta [BthPS3](https://docs.nefarius.at/projects/BthPS3/).

La aplicación admite un mando por sesión. Los gatillos de DirectInput son digitales. No transmite vibración, giroscopio ni gestos táctiles. Algunos juegos detectan a la vez el mando físico y el virtual.

## Compilar en Windows con .NET SDK 8

~~~powershell
dotnet publish Puente.csproj -c Release -o dist
~~~

El ejecutable se genera en la carpeta dist. Los perfiles locales se guardan en %LOCALAPPDATA%\PuentePS4.


## Generar el instalador

Usa PowerShell 7 e Inno Setup 6.4.3 con el idioma español instalado. Desde la raíz del repositorio, tras publicar en dist, ejecuta el siguiente comando con la ruta local de ISCC.exe.

~~~powershell
./installer/build.ps1 -Compiler 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
~~~

El script descarga los componentes en installer/vendor y comprueba firmas y hashes antes de compilar. El EXE queda en installer/out. Las licencias se incluyen en la carpeta Licencias de la instalación. El modo /VERIFYONLY=1 /LOG=verificacion.log extrae los cinco paquetes, verifica sus hashes y cancela la instalación. Busca PUENTE_PAYLOAD_OK en el registro. La cancelación intencional devuelve el código 1.
