using UnityEngine;
using System.Collections.Generic;
using System;

public class DataManager : MonoBehaviour
{
    private static DataManager _instance;
    public static DataManager Instance { get { return _instance; } }

    [System.Serializable]
    public class DatosPVT
    {
        public DateTime timestamp;
        public string gasActivo;
        public float presion;
        public float volumen;
        public float temperatura;
        public float posicionPiston;
        public string modoPiston;
        public bool fuegoActivo;
        public string idPractica;
    }

    [System.Serializable]
    public class PracticaActiva
    {
        public string idPractica;
        public string gasNombre;
        public DateTime fechaInicio;
        public List<DatosPVT> datos;

        // ✅ NUEVO: Datos finales de la práctica
        public DatosPVT datosFinales;
        public DateTime fechaFin;
        public bool estaCompletada = false;
    }

    public List<DatosPVT> datosHistoricos = new List<DatosPVT>();
    public string gasActivoActual = "VACIO";

    private Dictionary<string, PracticaActiva> practicasActivas = new Dictionary<string, PracticaActiva>();
    private PracticaActiva practicaActual = null;

    // ✅ NUEVO: Eventos para notificar cambios
    public System.Action<string> OnPracticaIniciada;
    public System.Action<PracticaActiva> OnPracticaFinalizada;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    // ✅ MEJORADO: Iniciar práctica
    public void IniciarPractica(string gasNombre)
    {
        // Si ya hay una práctica activa con este gas, no hacer nada
        if (practicasActivas.ContainsKey(gasNombre))
            return;

        string idPractica = $"{gasNombre}_{DateTime.Now:yyyyMMdd_HHmmss}";

        practicaActual = new PracticaActiva
        {
            idPractica = idPractica,
            gasNombre = gasNombre,
            fechaInicio = DateTime.Now,
            datos = new List<DatosPVT>()
        };

        practicasActivas[gasNombre] = practicaActual;
        Debug.Log($"🟢 DataManager - Práctica INICIADA: {gasNombre} (ID: {idPractica})");

        // ✅ Notificar evento
        OnPracticaIniciada?.Invoke(gasNombre);
    }

    // ✅ MEJORADO: Finalizar práctica con datos finales
    public void FinalizarPractica(string gasNombre)
    {
        if (practicasActivas.ContainsKey(gasNombre))
        {
            var practica = practicasActivas[gasNombre];
            practica.fechaFin = DateTime.Now;
            practica.estaCompletada = true;

            // ✅ GUARDAR DATOS FINALES (último dato registrado)
            if (practica.datos.Count > 0)
            {
                practica.datosFinales = practica.datos[practica.datos.Count - 1];
            }
            else
            {
                // Crear datos por defecto si no hay registros
                practica.datosFinales = new DatosPVT
                {
                    gasActivo = gasNombre,
                    presion = 1.0f,
                    volumen = 5.0f,
                    temperatura = 298f,
                    posicionPiston = 100f,
                    timestamp = DateTime.Now
                };
            }

            // Mover datos a histórico
            datosHistoricos.AddRange(practica.datos);

            Debug.Log($"🔴 DataManager - Práctica FINALIZADA: {gasNombre} - " +
                     $"{practica.datos.Count} muestras - " +
                     $"P: {practica.datosFinales.presion:F2} atm, " +
                     $"V: {practica.datosFinales.volumen:F3} m³");

            practicasActivas.Remove(gasNombre);

            if (practicaActual != null && practicaActual.gasNombre == gasNombre)
            {
                practicaActual = null;
            }

            // ✅ Notificar evento con datos completos
            OnPracticaFinalizada?.Invoke(practica);
        }
    }

    // ✅ MEJORADO: Registrar dato SIEMPRE actualizando gas activo
    public void RegistrarDato(float presion, float volumen, float temperatura, float posicionPiston, string modoPiston, bool fuegoActivo)
    {
        var nuevoDato = new DatosPVT
        {
            timestamp = DateTime.Now,
            gasActivo = gasActivoActual,
            presion = presion,
            volumen = volumen,
            temperatura = temperatura, // ✅ Este dato SÍ llega (298K)
            posicionPiston = posicionPiston,
            modoPiston = modoPiston,
            fuegoActivo = fuegoActivo,
            idPractica = practicaActual?.idPractica ?? "SIN_PRACTICA"
        };

        // ✅ CORRECCIÓN: Guardar SIEMPRE en práctica activa si existe
        if (practicaActual != null)
        {
            practicaActual.datos.Add(nuevoDato);
        }

        // ✅ Siempre guardar en histórico global
        datosHistoricos.Add(nuevoDato);
    }

    // ✅ MEJORADO: Actualizar gas activo SIEMPRE
    public void SetGasActivo(string gas)
    {
        gasActivoActual = gas;

        // ✅ INICIAR práctica automáticamente si es un gas nuevo
        if (gas != "VACIO" && !practicasActivas.ContainsKey(gas))
        {
            IniciarPractica(gas);
        }

        // ✅ FINALIZAR práctica si el gas se apaga
        if (gas == "VACIO" && practicaActual != null)
        {
            FinalizarPractica(practicaActual.gasNombre);
        }
    }

    // ✅ NUEVO: Obtener práctica completada por gas
    public PracticaActiva ObtenerPracticaCompletada(string gasNombre)
    {
        // Buscar en datos históricos la práctica más reciente de este gas
        var practicasDelGas = datosHistoricos.FindAll(d => d.gasActivo == gasNombre);
        if (practicasDelGas.Count > 0)
        {
            var ultimoDato = practicasDelGas[practicasDelGas.Count - 1];
            return new PracticaActiva
            {
                gasNombre = gasNombre,
                datosFinales = ultimoDato,
                fechaInicio = practicasDelGas[0].timestamp,
                fechaFin = ultimoDato.timestamp,
                estaCompletada = true
            };
        }
        return null;
    }

    // ✅ NUEVO: Obtener todas las prácticas completadas
    public List<PracticaActiva> ObtenerTodasPracticasCompletadas()
    {
        var practicas = new List<PracticaActiva>();
        var gasesRegistrados = ObtenerGasesRegistrados();

        foreach (var gas in gasesRegistrados)
        {
            if (gas != "VACIO")
            {
                var practica = ObtenerPracticaCompletada(gas);
                if (practica != null)
                    practicas.Add(practica);
            }
        }

        return practicas;
    }

    public List<DatosPVT> ObtenerDatosPorGas(string gasNombre)
    {
        if (practicasActivas.ContainsKey(gasNombre))
        {
            return new List<DatosPVT>(practicasActivas[gasNombre].datos);
        }
        else
        {
            return datosHistoricos.FindAll(dato => dato.gasActivo == gasNombre);
        }
    }

    public List<DatosPVT> ObtenerDatosPorPractica(string idPractica)
    {
        return datosHistoricos.FindAll(dato => dato.idPractica == idPractica);
    }

    

    public void LimpiarDatos()
    {
        datosHistoricos.Clear();
        practicasActivas.Clear();
        practicaActual = null;
    }

    public List<string> ObtenerGasesRegistrados()
    {
        var gases = new List<string>();
        foreach (var dato in datosHistoricos)
        {
            if (!gases.Contains(dato.gasActivo))
                gases.Add(dato.gasActivo);
        }
        return gases;
    }
}