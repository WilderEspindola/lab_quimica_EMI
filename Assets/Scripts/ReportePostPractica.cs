using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class ReportePostPractica : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject scrollView;
    public TextMeshProUGUI reportText;
    public Button toggleButton;

    [Header("Referencia a DataManager")]
    public DataManager dataManager;

    // Definiciones de colores
    private const string COLOR_TITULO = "#0000FF"; // Azul
    private const string COLOR_SEPARADOR = "#0000FF"; // Azul
    private const string COLOR_NOMBRE = "#000000"; // Negro
    private const string COLOR_TEXTO = "#000000"; // Negro
    private const string COLOR_VALORES = "#800080"; // Lila
    private const string COLOR_EXTRA = "#006400"; // Verde oscuro
    [Header("Botón Limpiar Reporte")]
    public Button limpiarButton; // Asigna el botón desde el Inspector

    [System.Serializable]
    public class PracticaUI
    {
        public string gasNombre;
        public DateTime inicio;
        public DateTime fin;
        public bool estaCompletada = false;

        // Datos del sistema
        public float presionFinal;
        public float volumenFinal;
        public float temperaturaFinal;
        public float posicionPistonFinal;
        public bool fuegoActivo;
    }

    private List<PracticaUI> practicasCompletadas = new List<PracticaUI>();
    private string gasActual = "VACIO";
    void Awake()
    {
        // ✅ OCULTAR INMEDIATAMENTE al cargar la escena
        if (limpiarButton != null)
        {
            limpiarButton.gameObject.SetActive(false);
        }
    }
    void Start()
    {
        scrollView.SetActive(false);
        // ✅ OCULTAR el botón al inicio también
        if (limpiarButton != null)
        {
            limpiarButton.gameObject.SetActive(false);
            limpiarButton.onClick.AddListener(LimpiarReporte);
        }
        reportText.text = $"<color={COLOR_TITULO}>REPORTE POST-PRÁCTICA</color>\n<color={COLOR_SEPARADOR}>─────────────────────</color>\n\n<color={COLOR_TEXTO}>Las prácticas aparecerán aquí después de realizarlas.</color>";

        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleReport);
        }

        // ✅ SUSCRIBIRSE A EVENTOS DEL DATAMANAGER
        if (dataManager != null)
        {
            dataManager.OnPracticaFinalizada += OnPracticaFinalizadaHandler;
        }
       
    }
    // ✅ NUEVO MÉTODO: Limpiar todos los reportes
    public void LimpiarReporte()
    {
        practicasCompletadas.Clear();

        if (dataManager != null)
        {
            dataManager.LimpiarDatos();
        }

        // Actualizar la UI para mostrar estado vacío
        MostrarReporteCompleto();

        Debug.Log("📋 Reporte limpiado exitosamente");
    }
    void OnDestroy()
    {
        // ✅ DESUSCRIBIRSE DE EVENTOS
        if (dataManager != null)
        {
            dataManager.OnPracticaFinalizada -= OnPracticaFinalizadaHandler;
        }
    }

    void Update()
    {
        // ✅ ACTUALIZAR GAS ACTUAL PARA EL REPORTE
        if (dataManager != null)
        {
            gasActual = dataManager.gasActivoActual;
        }
    }

    // ✅ MANEJADOR DE EVENTO: Cuando DataManager finaliza una práctica
    private void OnPracticaFinalizadaHandler(DataManager.PracticaActiva practicaData)
    {
        if (practicaData != null)
        {
            // Convertir datos de DataManager a formato UI
            var practicaUI = new PracticaUI
            {
                gasNombre = practicaData.gasNombre,
                inicio = practicaData.fechaInicio,
                fin = practicaData.fechaFin,
                estaCompletada = true
            };

            // ✅ COPIAR DATOS DEL SISTEMA
            if (practicaData.datosFinales != null)
            {
                practicaUI.presionFinal = practicaData.datosFinales.presion;
                practicaUI.volumenFinal = practicaData.datosFinales.volumen;
                practicaUI.temperaturaFinal = practicaData.datosFinales.temperatura;
                practicaUI.posicionPistonFinal = practicaData.datosFinales.posicionPiston;
                practicaUI.fuegoActivo = practicaData.datosFinales.fuegoActivo;
            }

            // Agregar a la lista de prácticas completadas
            practicasCompletadas.Add(practicaUI);

            Debug.Log($"📋 ReportePost - Práctica agregada: {practicaData.gasNombre} - " +
                     $"P: {practicaUI.presionFinal:F2} atm, V: {practicaUI.volumenFinal:F3} m³");

            // Si el reporte está abierto, actualizarlo
            if (scrollView.activeSelf)
            {
                MostrarReporteCompleto();
            }
        }
    }

    public void ToggleReport()
    {
        bool mostrarReporte = !scrollView.activeSelf;

        scrollView.SetActive(mostrarReporte);

        // ✅ MOSTRAR/OCULTAR el botón junto con el ScrollView
        if (limpiarButton != null)
        {
            limpiarButton.gameObject.SetActive(mostrarReporte);
        }

        if (mostrarReporte)
        {
            CargarPracticasDesdeDataManager();
            MostrarReporteCompleto();
        }
    }

    // ✅ CARGAR PRÁCTICAS EXISTENTES DEL DATAMANAGER
    private void CargarPracticasDesdeDataManager()
    {
        if (dataManager != null)
        {
            var practicasData = dataManager.ObtenerTodasPracticasCompletadas();
            practicasCompletadas.Clear();

            foreach (var practicaData in practicasData)
            {
                var practicaUI = new PracticaUI
                {
                    gasNombre = practicaData.gasNombre,
                    inicio = practicaData.fechaInicio,
                    fin = practicaData.fechaFin,
                    estaCompletada = true
                };

                if (practicaData.datosFinales != null)
                {
                    practicaUI.presionFinal = practicaData.datosFinales.presion;
                    practicaUI.volumenFinal = practicaData.datosFinales.volumen;
                    practicaUI.temperaturaFinal = practicaData.datosFinales.temperatura;
                    practicaUI.posicionPistonFinal = practicaData.datosFinales.posicionPiston;
                    practicaUI.fuegoActivo = practicaData.datosFinales.fuegoActivo;
                }

                practicasCompletadas.Add(practicaUI);
            }

            Debug.Log($"📋 Cargadas {practicasCompletadas.Count} prácticas desde DataManager");
        }
    }

    // ✅ MODIFICAR MostrarReporteCompleto para el estado vacío
    // ✅ MODIFICAR MostrarReporteCompleto para el estado vacío
    private void MostrarReporteCompleto()
    {
        string contenido = $"<color={COLOR_TITULO}>📊 REPORTE POST-PRÁCTICA</color>\n";
        contenido += $"<color={COLOR_SEPARADOR}>─────────────────────────</color>\n\n";

        if (practicasCompletadas.Count == 0)
        {
            contenido += $"<color={COLOR_TEXTO}>No se han completado prácticas en esta sesión.</color>\n";
            contenido += $"<color={COLOR_EXTRA}>Realice una práctica para generar datos.</color>\n";
        }
        else
        {
            contenido += $"<color={COLOR_TITULO}>Estado actual:</color>\n";
            contenido += $"<color={COLOR_TEXTO}>• Gas detectado:</color> <color={COLOR_VALORES}>{gasActual}</color>\n";
            contenido += $"<color={COLOR_TEXTO}>• Prácticas en sesión:</color> <color={COLOR_VALORES}>{practicasCompletadas.Count}</color>\n\n";

            contenido += $"<color={COLOR_TITULO}>PRÁCTICAS COMPLETADAS:</color>\n\n";

            foreach (var practica in practicasCompletadas)
            {
                contenido += $"<color={COLOR_NOMBRE}>🔬 {practica.gasNombre}</color>\n";
                contenido += $"<color={COLOR_TITULO}>⏰ Duración:</color> <color={COLOR_VALORES}>{(practica.fin - practica.inicio):mm\\:ss}</color>\n";
                contenido += $"<color={COLOR_TEXTO}>🕐</color> <color={COLOR_VALORES}>{practica.inicio:HH:mm:ss}</color> <color={COLOR_TEXTO}>→</color> <color={COLOR_VALORES}>{practica.fin:HH:mm:ss}</color>\n";

                contenido += $"<color={COLOR_TITULO}>📊 DATOS FINALES DEL SISTEMA:</color>\n";
                contenido += $"<color={COLOR_TEXTO}>   • Presión:</color> <color={COLOR_VALORES}>{practica.presionFinal:F2} atm</color>\n";
                contenido += $"<color={COLOR_TEXTO}>   • Volumen:</color> <color={COLOR_VALORES}>{practica.volumenFinal:F3} m³</color>\n";
                contenido += $"<color={COLOR_TEXTO}>   • Temperatura:</color> <color={COLOR_VALORES}>{practica.temperaturaFinal:F1} K</color>\n";
                contenido += $"<color={COLOR_TEXTO}>   • Posición pistón:</color> <color={COLOR_VALORES}>{practica.posicionPistonFinal:F1}%</color>\n";

                contenido += $"<color={COLOR_SEPARADOR}>─────────────────────────</color>\n\n";
            }
        }

        contenido += $"\n<color={COLOR_EXTRA}>📅 Generado:</color> <color={COLOR_VALORES}>{DateTime.Now:dd/MM/yyyy HH:mm:ss}</color>";
        reportText.text = contenido;
    }

    // ✅ MÉTODOS PARA OTROS SCRIPTS (compatibilidad)
    public void IniciarPractica(string gasNombre)
    {
        Debug.Log($"📝 IniciarPractica llamado: {gasNombre}");
        if (dataManager != null)
        {
            dataManager.IniciarPractica(gasNombre);
        }
    }

    public void FinalizarPractica(string gasNombre)
    {
        Debug.Log($"📝 FinalizarPractica llamado: {gasNombre}");
        if (dataManager != null)
        {
            dataManager.FinalizarPractica(gasNombre);
        }
    }

    public void RegistrarEventoPractica(string gasNombre, string tipoEvento, string descripcion, float valorAnterior = 0, float valorNuevo = 0)
    {
        Debug.Log($"📝 Evento: {gasNombre} - {descripcion}");
    }

    public void RegistrarPracticaRealizada(string nombreGas)
    {
        Debug.Log($"✅ Práctica registrada: {nombreGas}");
        if (dataManager != null)
        {
            dataManager.FinalizarPractica(nombreGas);
        }
    }

    // ✅ NUEVO: Forzar actualización del reporte
    public void ActualizarReporte()
    {
        CargarPracticasDesdeDataManager();
        if (scrollView.activeSelf)
        {
            MostrarReporteCompleto();
        }
    }
}