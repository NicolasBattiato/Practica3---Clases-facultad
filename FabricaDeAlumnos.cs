/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:14
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_3
{
	/// <summary>
	/// Description of FabricaDeAlumnos.
	/// </summary>
	public class FabricaDeAlumnos : IFabricaDeComparables
	{
		private GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
		private LectorDeDatos lector = new LectorDeDatos();
		
		public override IComparable crearAleatorio(){
			
			return new Alumno(generador.StringAleatorio(10), generador.NumeroAleatorio(100));
			
		}
		
		public override IComparable crearPorTeclado(){
			
			Console.WriteLine("Ingrese el nombre del alumno: ");
	        string nombre = lector.stringPorTeclado();
	        Console.WriteLine("Ingrese la nota del alumno: ");
	        int nota = lector.numeroPorTeclado();
	        return new Alumno(nombre, nota);
		}
		
		public FabricaDeAlumnos()
		{
		}
	}
}
