/*
 * Creado por SharpDevelop.
 * Usuario: nicol
 * Fecha: 4/10/2025
 * Hora: 17:42
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practica_3
{
	/// <summary>
	/// Description of FabricaDeComparables.
	/// </summary>
	public abstract class FabricaDeComparables
	{
		public static IComparable crearAleatoriamente(int opcion){
			
			GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
			
			switch(opcion){
				
				case 1:
					
					return new Numero(generador.NumeroAleatorio(100));
				
				case 2:
					
					return new Alumno(generador.StringAleatorio(10), generador.NumeroAleatorio(100));
					
				default:
					 
					throw new ArgumentException("Opcion no Valida");
			}
		}
		
		public static IComparable crearPorTeclado(int opcion){
			
			LectorDeDatos lector = new LectorDeDatos();
			
			switch(opcion){
					
				case 1:
					
					return new Numero(lector.numeroPorTeclado());
				
				case 2: 
					
					Console.WriteLine("Ingrese el nombre del alumno: ");
					string nombre = lector.stringPorTeclado();
					Console.WriteLine("Ingrese la nota del alumno:  ");
					int nota = lector.numeroPorTeclado();
					return new Alumno(nombre, nota);
				
				default:
					
					throw new ArgumentException("Opcion no Valida");
					
			}
		}
		
		public FabricaDeComparables()
		{
		}
	}
}
