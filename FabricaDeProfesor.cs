/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 18:54
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_3
{
	/// <summary>
	/// Description of FabricaDeProfesor.
	/// </summary>
	public class FabricaDeProfesor
	{
		
		private GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
		private LectorDeDatos lector = new LectorDeDatos();
		
		public Profesor crearAleatorio(){
			
			return new Profesor(generador.StringAleatorio(10), generador.NumeroAleatorio(100));
		}
		
		public Profesor crearPorTeclado(){
			
			Console.WriteLine("Ingrese el nombre del profesor: ");
			string nombre = lector.stringPorTeclado();
			Console.WriteLine("Ingrese la antiguedad del profesor: ");
			int antiguedad = lector.numeroPorTeclado();
			return new Profesor(nombre, antiguedad);
		}
		
		public FabricaDeProfesor()
		{
		}
	}
}
