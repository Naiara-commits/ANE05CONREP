using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

// Ejercicio 1 - Ejecución secuencial en el hilo principal.
public class CubeRotation : MonoBehaviour
{

    public Vector3 velocidadGiro = new Vector3(30f, 90f, 0f);   //Grados x segundo
    public float umbralBloqueoMs = 100f;    //Avisador si tarda
    public int elementosPequena = 100_000;  //Carga baja
    public int repeticionesPequena = 10;
    public int elementosGrande = 5_000_000; //Carga alta
    public int repeticionesGrande = 20;
    //Cubo 
    void Update()
    {

        transform.Rotate(velocidadGiro * Time.deltaTime);
        float deltaMs = Time.unscaledDeltaTime * 1000f;
        if (deltaMs > umbralBloqueoMs)
        {
            Debug.LogWarning($"[Cubo] Frame bloqueado: {deltaMs:F1} ms (frame {Time.frameCount})");
        }
    }
    //Botones del Canvas
    public void CargaPequena()
    {
        Ejecutar(elementosPequena, repeticionesPequena, "Pequeña");
    }
    public void CargaGrande()
    {
        Ejecutar(elementosGrande, repeticionesGrande, "Grande");
    }
    void Ejecutar(int elementos, int repeticiones, string etiqueta)
    {
        // Los datos se generan fuera de la medición: solo medimos el cálculo
        double[] datos = GenerarDatos(elementos);
        var sw = Stopwatch.StartNew();
        double suma = ProcesarSecuencial(datos, repeticiones);
        sw.Stop();
        Debug.Log($"[Ej1 {etiqueta}] {elementos:N0} elem x {repeticiones} rep -> " + $"suma = {suma:F6} | {sw.Elapsed.TotalMilliseconds:F2} ms | frame {Time.frameCount}");
    }
    // Genera la colección de números a partir de sus 
    public static double[] GenerarDatos(int numElementos)
    {
        double[] datos = new double[numElementos];
        for (int i = 0; i < numElementos; i++)
        {
            datos[i] = i * 0.5;

        }
        return datos;
    }
    // Trabajo sobre un solo elemento: raíz, seno y coseno repetidos
    public static double ProcesarElemento(double x, int repeticiones)
    {
        double v = x;
        for (int r = 0; r < repeticiones; r++)
        {
            v = Math.Sqrt(Math.Abs(v) + 1.0) + Math.Sin(v * 0.001) * Math.Cos(v * 0.002);
        }
        return v;
    }
    // Recorre toda la colección con un for normal y devuelve la suma (resultado verificable)
    public static double ProcesarSecuencial(double[] datos, int repeticiones)
    {

        double suma = 0.0;
        for (int i = 0; i < datos.Length; i++)
        {
            suma += ProcesarElemento(datos[i], repeticiones);
        }
        return suma;

    }
}
 
