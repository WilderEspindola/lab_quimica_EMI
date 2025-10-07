using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FlowManager : MonoBehaviour
{
    // Variables para coeficientes (A-F)
    public int A, B, C, D, E, F;

    // Sistema de sockets y gestos
    public List<GameObject> Sockets = new List<GameObject>();
    public GameObject HandAnimation;
    public List<GameObject> Keypads = new List<GameObject>(); // Arrastra todos los keypads aquí en el Inspector
    public List<GameObject> PasscodeDisplays = new List<GameObject>(); // Arrastrar displays en Inspector
    public List<GameObject> Cubes = new List<GameObject>(); // Arrastrar los 6 cubos en el Inspector

    // Variables para ecuaciones químicas
    private ReactionManager.SerializableChemicalEquation currentEquation;
    private Dictionary<char, string> variableAssignments = new Dictionary<char, string>();
    private Dictionary<char, int> keypadValues = new Dictionary<char, int>();

    // Añade esta variable al inicio de la clase FlowManager
    [Header("Efectos de Sonido")]
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip defeatSound; // ← NUEVA VARIABLE
    [SerializeField] private AudioClip botonClickSound;
    private AudioSource audioSource;
    // Agregar esta variable al inicio de la clase FlowManager
    private bool equationBalanced = false;
    public GameObject letrasContainer; // Arrastra el objeto vacío con todas las letras aquí en el Inspector
    public GameObject botonPrincipal;   // Arrastra el botón principal aquí en el Inspector
    public GameObject botonSecundario;  // Arrastra el botón secundario aquí en el Inspector
    public GameObject botonPrincipal2;  
    public GameObject botonSecundario2; 
                                        
    [Header("Sistema de Reportes")]
    public GameObject reporteBotonPrimario;
    public GameObject reporteBotonSecundario;
    public TextMeshProUGUI reporteTexto;
    public GameObject scrollContent; 
    public GameObject botonLimpiarReporte;

    [Header("Configuración Scroll")]
    public ScrollRect reporteScrollRect; 
    [System.Serializable]
    public class EquationAttempt
    {
        public string equation;
        public string equationType;
        public bool wasBalanced;
        public float timeTaken;
        public int attempts;
        public System.String timestamp;
    }

    private List<EquationAttempt> equationHistory = new List<EquationAttempt>();
    private float equationStartTime;
    private int attemptsCount;
    public static FlowManager Instance;
    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);

            // ✅ INICIALIZAR COMO SIEMPRE (RESET COMPLETO)
            InitializeKeypadValues();
            InitializeGame();
        }
        else
        {
            // ✅ SI YA EXISTE INSTANCIA, MANTENER DATOS PERO RESETEAR INTERFAZ
            Destroy(this.gameObject);
            return;
        }

        DontDestroyOnLoad(this.gameObject);

        // Obtener o añadir AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Suscripciones a eventos
        KeypadLock.OnKeypadValueChanged += UpdateKeypadValue;
        KeypadLock2.OnKeypadValueChanged += UpdateKeypadValue;
        KeypadLock3.OnKeypadValueChanged += UpdateKeypadValue;
        KeypadLock4.OnKeypadValueChanged += UpdateKeypadValue;
        KeypadLock5.OnKeypadValueChanged += UpdateKeypadValue;
        KeypadLock6.OnKeypadValueChanged += UpdateKeypadValue;
    }

    private void InitializeKeypadValues()
    {
        keypadValues.Clear();
        keypadValues.Add('A', 1);
        keypadValues.Add('B', 1);
        keypadValues.Add('C', 1);
        keypadValues.Add('D', 1);
        keypadValues.Add('E', 1);
        keypadValues.Add('F', 1);

        // Actualizar variables de coeficientes
        A = B = C = D = E = F = 1;
    }

    private void InitializeGame()
    {
        // ✅ CARGAR DATOS PERSISTENTES AL INICIAR
        LoadPersistentData();

        // Mensajes y UI básica
        GameManager.Instance.UI_Messages.richText = true;
        GameManager.Instance.UI_Messages.text =
        "<align=center>"
        + "¡Hola!\n"  // Azul claro
        + "Vamos a balancear ecuaciones químicas\n"  // Azul estándar
        + "<color=#000000><b>!!haz un gesto para comenzar!!</b></color>\n"  // Negro
        + "</align>";

        // Asegurar que el texto se muestre correctamente
        GameManager.Instance.UI_Messages.richText = true;
        GameManager.Instance.UI_Messages.alignment = TextAlignmentOptions.Center;
        GameManager.Instance.Timer.enabled = false;
        GameManager.Instance.MathematicsValues.gameObject.SetActive(false);

        // Gestos
        GameManager.Instance.RightThumbsUp.gameObject.SetActive(true);
        GameManager.Instance.RightShaka.gameObject.SetActive(true);
        GameManager.Instance.LeftThumbsUp.gameObject.SetActive(false);

        // Ocultación completa de elementos interactivos
        DisableSockets();
        HandAnimation.SetActive(false);

        // Ocultar TODOS los keypads y sus displays
        foreach (var keypad in Keypads)
        {
            if (keypad != null) keypad.SetActive(false);
        }

        foreach (var display in PasscodeDisplays)
        {
            if (display != null) display.SetActive(false);
        }
        // Ocultar cubos al inicio
        foreach (var cube in Cubes)
        {
            if (cube != null) cube.SetActive(false);
        }
        // Ocultar el contenedor de letras y todos los botones al inicio
        if (letrasContainer != null) letrasContainer.SetActive(false);
        if (botonPrincipal != null) botonPrincipal.SetActive(false);
        if (botonSecundario != null) botonSecundario.SetActive(false);
        if (botonPrincipal2 != null) botonPrincipal2.SetActive(false);    // ← NUEVO
        if (botonSecundario2 != null) botonSecundario2.SetActive(false);  // ← NUEVO
        if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(false);
        if (reporteBotonSecundario != null) reporteBotonSecundario.SetActive(false);
        // ✅ VERIFICAR SI MOSTRAR REPORTE (solo si hay datos)
        if (equationHistory.Count > 0)
        {
            if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(true);
            
        }
        else
        {
            if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(false);
        }
        // ✅ OCULTAR BOTÓN LIMPIAR AL INICIO
        if (botonLimpiarReporte != null) botonLimpiarReporte.SetActive(false);
    }

    // --- Gestos ---
    public void RightHandThumpsUpPerformed()
    {
        // ✅ NUEVO: Resetear coeficientes al entrar a práctica
        ResetCoefficients();
        InitializeKeypadValues();

        GameManager.Instance.UI_Messages.text =
        "<align=center>"
        + "<b>MODO PRÁCTICA</b>\n"
        + "<color=#000000>Usa los <b>keypads</b> para ajustar valores</color>\n"
        + "<color=#000000><b>!!haz un gesto para salir!!</b></color>"
        + "</align>";
        GameManager.Instance.RightThumbsUp.gameObject.SetActive(false);
        GameManager.Instance.RightShaka.gameObject.SetActive(false);
        GameManager.Instance.LeftThumbsUp.gameObject.SetActive(true);
        GameManager.Instance.MathematicsValues.gameObject.SetActive(true);
        EnableSockets();
        HandAnimation.SetActive(true);
        // Mostrar TODOS los keypads y displays en modo práctica
        foreach (var keypad in Keypads)
        {
            if (keypad != null) keypad.SetActive(true);
        }

        foreach (var display in PasscodeDisplays)
        {
            if (display != null) display.SetActive(true);
        }
        // Mostrar cubos SOLO en práctica
        foreach (var cube in Cubes)
        {
            if (cube != null) cube.SetActive(true);
        }
        // Mostrar el contenedor de letras y botones principales en modo práctica
        if (letrasContainer != null) letrasContainer.SetActive(true);
        if (botonPrincipal != null) botonPrincipal.SetActive(true);
        if (botonPrincipal2 != null) botonPrincipal2.SetActive(true);  // ← NUEVO

        // Los botones secundarios inician ocultos (se mostrarán al hacer clic en los principales)
        if (botonSecundario != null) botonSecundario.SetActive(false);
        if (botonSecundario2 != null) botonSecundario2.SetActive(false);  // ← NUEVO
                                                                          // Mostrar botón primario de reporte en modo práctica
                                                                          // OCULTAR botones de reporte en modo práctica
        if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(false);
        if (reporteBotonSecundario != null) reporteBotonSecundario.SetActive(false);
        // ✅ OCULTAR BOTÓN LIMPIAR EN MODO PRÁCTICA
        if (botonLimpiarReporte != null) botonLimpiarReporte.SetActive(false);
    }
    public void ToggleBotonSecundario()
    {
        // Reproducir sonido al hacer clic
        ReproducirSonidoBoton();

        if (botonSecundario != null)
        {
            bool estadoActual = botonSecundario.activeSelf;
            botonSecundario.SetActive(!estadoActual);

        }
    }

    // ← NUEVO MÉTODO para el segundo botón
    public void ToggleBotonSecundario2()
    {
        // Reproducir sonido al hacer clic
        ReproducirSonidoBoton();

        if (botonSecundario2 != null)
        {
            bool estadoActual = botonSecundario2.activeSelf;
            botonSecundario2.SetActive(!estadoActual);
        }
    }
    // Método específico para el botón de reporte
    // Método específico para el botón de reporte - VERSIÓN OPTIMIZADA
    // Método específico para el botón de reporte - RESPETA CONFIGURACIÓN INSPECTOR
    // Método específico para el botón de reporte - CON BOTÓN LIMPIAR
    // Método específico para el botón de reporte - CORREGIDO
    public void ToggleReportePanel()
    {
        ReproducirSonidoBoton();

        if (reporteBotonSecundario != null)
        {
            bool estadoActual = reporteBotonSecundario.activeSelf;
            reporteBotonSecundario.SetActive(!estadoActual);

            // ✅ MOSTRAR/OCULTAR BOTÓN LIMPIAR JUNTO CON EL PANEL
            if (botonLimpiarReporte != null)
            {
                botonLimpiarReporte.SetActive(!estadoActual);
            }

            if (!estadoActual && reporteTexto != null)
            {
                // ✅ CONFIGURACIÓN PARA WRAPPING
                reporteTexto.textWrappingMode = TextWrappingModes.Normal;
                reporteTexto.overflowMode = TextOverflowModes.Truncate;
                reporteTexto.horizontalAlignment = HorizontalAlignmentOptions.Left;

                // ✅ GENERAR REPORTE
                reporteTexto.text = GenerateReport();

                // ✅ MEJORAR ESPACIADO
                reporteTexto.lineSpacing = 1.2f;
                reporteTexto.paragraphSpacing = 6f;

                // ✅ CONFIGURACIÓN DEL SCROLLVIEW
                if (reporteScrollRect != null)
                {
                    reporteScrollRect.verticalNormalizedPosition = 1f;
                    reporteScrollRect.inertia = true;
                    reporteScrollRect.decelerationRate = 0.135f;
                }

                // ✅ FORZAR ACTUALIZACIÓN DEL LAYOUT
                if (scrollContent != null)
                {
                    Canvas.ForceUpdateCanvases();
                    LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContent.GetComponent<RectTransform>());
                }

                // ✅ REAJUSTAR EN EL SIGUIENTE FRAME (CORREGIDO)
                StartCoroutine(AdjustAfterFrame());

                Debug.Log("Reporte generado con " + equationHistory.Count + " ecuaciones");
            }
            else if (estadoActual)
            {
                // ✅ Cuando se oculta el panel, también ocultar el botón limpiar
                if (botonLimpiarReporte != null)
                {
                    botonLimpiarReporte.SetActive(false);
                }
            }
        }
    }

    // ✅ CORRUTINA CORREGIDA - AÑADIR ESTA AL CÓDIGO
    private IEnumerator AdjustAfterFrame()
    {
        yield return new WaitForEndOfFrame();

        // ✅ FORZAR ACTUALIZACIÓN FINAL DEL TEXTO
        if (reporteTexto != null)
        {
            reporteTexto.ForceMeshUpdate();
        }

        // ✅ ACTUALIZAR LAYOUT
        if (scrollContent != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContent.GetComponent<RectTransform>());
        }

        // ✅ RESETEAR SCROLL AL TOPE
        if (reporteScrollRect != null)
        {
            reporteScrollRect.verticalNormalizedPosition = 1f;
        }
    }
    // ✅ NUEVO MÉTODO: Limpiar todos los datos del reporte
    public void LimpiarReporte()
    {
        ReproducirSonidoBoton(); // Reproducir sonido al hacer clic

        // ✅ LIMPIAR DATOS EN MEMORIA
        equationHistory.Clear();

        // ✅ LIMPIAR DATOS PERSISTENTES
        PlayerPrefs.DeleteKey("EquationHistoryCount");

        // Eliminar todas las ecuaciones guardadas
        for (int i = 0; i < 100; i++) // Número suficiente para cubir todas
        {
            string key = "Equation_" + i;
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
            }
            else
            {
                break; // Salir cuando no haya más keys
            }
        }
        PlayerPrefs.Save();

        // ✅ ACTUALIZAR INTERFAZ
        if (reporteTexto != null)
        {
            reporteTexto.text = "<align=center><color=blue><b>📊</b></color>\n\nReporte limpiado correctamente\n\nNo hay datos de rendimiento</align>";
        }

        // ✅ OCULTAR BOTÓN PRIMARIO DE REPORTE (ya no hay datos)
        if (reporteBotonPrimario != null)
        {
            reporteBotonPrimario.SetActive(false);
        }

        // ✅ OPCIONAL: Cerrar el panel de reporte automáticamente
        if (reporteBotonSecundario != null)
        {
            reporteBotonSecundario.SetActive(false);
        }

        // ✅ OCULTAR BOTÓN LIMPIAR TAMBIÉN
        if (botonLimpiarReporte != null)
        {
            botonLimpiarReporte.SetActive(false);
        }

        Debug.Log("Todos los datos del reporte han sido limpiados");
    }

    // Método para reproducir sonido (compartido por todos los botones)
    public void ReproducirSonidoBoton()
    {
        if (botonClickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(botonClickSound);
        }
    }
    public void RightShakaPerformed()
    {
        // ✅ NUEVO: Resetear coeficientes al entrar a práctica
        ResetCoefficients();
        InitializeKeypadValues();

        GameManager.Instance.UI_Messages.text = "¡Balancea la ecuación!";
        GameManager.Instance.RightThumbsUp.gameObject.SetActive(false);
        GameManager.Instance.RightShaka.gameObject.SetActive(false);
        GameManager.Instance.MathematicsValues.gameObject.SetActive(true);
        GameManager.Instance.LeftThumbsUp.gameObject.SetActive(false); // Ocultar hasta terminar
        StartNewChemicalEquation();
        StartCountdown();
        // Ocultar cubos en modo juego
        foreach (var cube in Cubes)
        {
            if (cube != null) cube.SetActive(false);
        }
        // Ocultar el contenedor de letras y todos los botones en modo juego
        if (letrasContainer != null) letrasContainer.SetActive(false);
        if (botonPrincipal != null) botonPrincipal.SetActive(false);
        if (botonSecundario != null) botonSecundario.SetActive(false);
        if (botonPrincipal2 != null) botonPrincipal2.SetActive(false);    // ← NUEVO
        if (botonSecundario2 != null) botonSecundario2.SetActive(false);  // ← NUEVO
                                                                          // OCULTAR botones de reporte en modo juego también
        if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(false);
        if (reporteBotonSecundario != null) reporteBotonSecundario.SetActive(false);
        // ✅ OCULTAR BOTÓN LIMPIAR EN MODO JUEGO
        if (botonLimpiarReporte != null) botonLimpiarReporte.SetActive(false);
    }

    public void LeftHandThumpsUpPerformed()
    {
        // ✅ 1. GUARDAR DATOS TEMPORALMENTE ANTES DE REINICIAR
        List<EquationAttempt> tempHistory = new List<EquationAttempt>(equationHistory);

        // ✅ 2. REINICIAR ESCENA (COMPORTAMIENTO ORIGINAL)
        RestartScene();

        // ✅ 3. RESTAURAR DATOS DESPUÉS DEL REINICIO
        StartCoroutine(RestoreDataAfterRestart(tempHistory));
    }

    // ✅ NUEVO MÉTODO: Restaurar datos después del reinicio
    private IEnumerator RestoreDataAfterRestart(List<EquationAttempt> savedHistory)
    {
        // Esperar a que la escena se recargue completamente
        yield return new WaitForSeconds(0.1f);

        // Restaurar el historial
        equationHistory = new List<EquationAttempt>(savedHistory);

        // ✅ MOSTRAR REPORTE SOLO SI HAY DATOS
        if (equationHistory.Count > 0 && reporteBotonPrimario != null)
        {
            reporteBotonPrimario.SetActive(true);
            Debug.Log("Reporte activado. Ecuaciones en historial: " + equationHistory.Count);
        }
    }
    // NUEVO MÉTODO PARA SALIR DE MODOS Y MOSTRAR REPORTE
    public void SalirModoYMostrarReporte()
    {
        // ✅ 1. RESETEAR COEFICIENTES VISUALES (para que no persistan)
        ResetCoefficients();
        InitializeKeypadValues(); // Resetear valores internos también

        // ✅ 2. RESTAURAR ESTADO INICIAL (mensajes originales)
        GameManager.Instance.UI_Messages.text =
            "<align=center>"
            + "¡Hola!\n"
            + "Vamos a balancear ecuaciones químicas\n"
            + "<color=#000000><b>!!haz un gesto para comenzar!!</b></color>\n"
            + "</align>";

        // ✅ 3. Configuración UI original
        GameManager.Instance.Timer.enabled = false;
        GameManager.Instance.MathematicsValues.gameObject.SetActive(false);
        GameManager.Instance.RightThumbsUp.gameObject.SetActive(true);
        GameManager.Instance.RightShaka.gameObject.SetActive(true);
        GameManager.Instance.LeftThumbsUp.gameObject.SetActive(false);

        // ✅ 4. OCULTAR ELEMENTOS DE JUEGO (como antes)
        DisableSockets();
        HandAnimation.SetActive(false);

        foreach (var keypad in Keypads)
            if (keypad != null) keypad.SetActive(false);

        foreach (var display in PasscodeDisplays)
            if (display != null) display.SetActive(false);

        foreach (var cube in Cubes)
            if (cube != null) cube.SetActive(false);

        if (letrasContainer != null) letrasContainer.SetActive(false);
        if (botonPrincipal != null) botonPrincipal.SetActive(false);
        if (botonSecundario != null) botonSecundario.SetActive(false);
        if (botonPrincipal2 != null) botonPrincipal2.SetActive(false);
        if (botonSecundario2 != null) botonSecundario2.SetActive(false);

        // ✅ 5. MOSTRAR REPORTE SOLO SI HAY DATOS
        if (equationHistory.Count > 0)
        {
            if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(true);
        }
        else
        {
            if (reporteBotonPrimario != null) reporteBotonPrimario.SetActive(false);
        }

        if (reporteBotonSecundario != null) reporteBotonSecundario.SetActive(false);

        // ✅ 6. Resetear estado interno (sin perder datos históricos)
        equationBalanced = false;
        currentEquation = null;

        Debug.Log("Modo reiniciado. Coeficientes reseteados. Historial: " + equationHistory.Count + " ecuaciones");
    }


    // --- Temporizador ---
    public void StartCountdown()
    {
        GameManager.Instance.Timer.enabled = true;
        StartCoroutine(CountdownCoroutine());
    }

    private IEnumerator CountdownCoroutine()
    {
        int countdownTime = 60; // para cambiar el tiempo de la prueba
        while (countdownTime >= 0)
        {
            GameManager.Instance.Timer.GetComponent<TextMeshProUGUI>().text = countdownTime.ToString();
            yield return new WaitForSeconds(1f);
            countdownTime--;
        }
        OnCountdownFinished();
    }

    private void OnCountdownFinished()
    {
        if (equationBalanced) return;

        GameManager.Instance.Timer.enabled = false;

        // ✅ MENSAJE ORIGINAL (NO MODIFICAR)
        GameManager.Instance.UI_Messages.text = "<align=center>¡¡UPS!! ECUACION DESBALANCEADA\n" +
                                             "<color=#000000><b>!!haz un gesto para salir!!</b></color></align>";

        if (defeatSound != null && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(defeatSound);
        }

        // ✅ COMPORTAMIENTO ORIGINAL: Activar gesto de salida
        GameManager.Instance.LeftThumbsUp.gameObject.SetActive(true);
        SaveEquationResult(false);

        // ❌ ELIMINAR la llamada a SalirModoYMostrarReporte()
        // ✅ Solo guardar datos, no salir automáticamente
    }
    // ✅ MÉTODO PARA GUARDAR DATOS DE FORMA PERSISTENTE
    private void SavePersistentData()
    {
        // Guardar en PlayerPrefs para persistencia real
        PlayerPrefs.SetInt("EquationHistoryCount", equationHistory.Count);

        for (int i = 0; i < equationHistory.Count; i++)
        {
            string key = "Equation_" + i;
            string data = JsonUtility.ToJson(equationHistory[i]);
            PlayerPrefs.SetString(key, data);
        }
        PlayerPrefs.Save();
    }

    // ✅ MÉTODO PARA CARGAR DATOS PERSISTENTES
    private void LoadPersistentData()
    {
        equationHistory.Clear();

        int count = PlayerPrefs.GetInt("EquationHistoryCount", 0);
        for (int i = 0; i < count; i++)
        {
            string key = "Equation_" + i;
            if (PlayerPrefs.HasKey(key))
            {
                string data = PlayerPrefs.GetString(key);
                EquationAttempt attempt = JsonUtility.FromJson<EquationAttempt>(data);
                equationHistory.Add(attempt);
            }
        }
    }

    // Método para guardar resultados de ecuación
    private void SaveEquationResult(bool balanced)
    {
        if (currentEquation == null) return;

        EquationAttempt attempt = new EquationAttempt();

        // Construir string de la ecuación
        string equationString = "";
        foreach (var reactant in currentEquation.reactants)
        {
            equationString += reactant.formula + " + ";
        }
        equationString = equationString.TrimEnd(' ', '+') + " → ";
        foreach (var product in currentEquation.products)
        {
            equationString += product.formula + " + ";
        }
        attempt.equation = equationString.TrimEnd(' ', '+');

        attempt.equationType = currentEquation.reactionType;
        attempt.wasBalanced = balanced;
        attempt.timeTaken = Time.time - equationStartTime;
        attempt.attempts = attemptsCount;
        attempt.timestamp = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        equationHistory.Add(attempt);

        // ✅ GUARDAR EN PERSISTENCIA
        SavePersistentData();

        Debug.Log("Ecuación guardada en historial: " + attempt.equation);
    }
    // Método para generar reporte
    // Método para generar reporte - VERSIÓN OPTIMIZADA PARA SCROLLVIEW
    // Método para generar reporte - SIN TAMAÑOS (respeta configuración Inspector)
    // Método para generar reporte - SIN TAMAÑOS (respeta configuración Inspector)
    // Método para generar reporte - SIN FECHAS Y CON NUEVOS COLORES
    private string GenerateReport()
    {
        if (equationHistory.Count == 0)
        {
            return "<align=center><color=blue><b></b></color>\nNo hay datos de rendimiento aún\nComplete algunas ecuaciones primero</align>";
        }

        int total = equationHistory.Count;
        int balanced = equationHistory.Count(a => a.wasBalanced);
        float successRate = total > 0 ? ((float)balanced / total) * 100 : 0;

        // ✅ ENCABEZADO EN AZUL
        string report = "<align=center><color=blue><b> REPORTE DE DESEMPEÑO</b></color></align>\n";

        // ✅ ESTADÍSTICAS PRINCIPALES (NEGRO para variables, LILA/VERDE para datos)
        report += "<align=left>";
        report += $"<color=black><b>• Ecuaciones intentadas:</b></color> <color=#8A2BE2>{total}</color>\n";
        report += $"<color=black><b>• Ecuaciones balanceadas:</b></color> <color=#2E8B57>{balanced}</color>\n";
        report += $"<color=black><b>• Tasa de éxito:</b></color> <color=#8A2BE2>{successRate:F1}%</color>\n";

        // Tiempo promedio
        if (balanced > 0)
        {
            float avgTime = equationHistory.Where(a => a.wasBalanced).Average(a => a.timeTaken);
            report += $"<color=black><b>• Tiempo promedio:</b></color> <color=#2E8B57>{avgTime:F1} segundos</color>\n";
        }
        report += "</align>\n";

        // ✅ LÍNEA SEPARADORA
        report += "<color=blue>────────────────────────────</color>\n";

        // ✅ DETALLE DE ECUACIONES (TÍTULO EN AZUL)
        report += "<align=left><color=blue><b> DETALLE POR ECUACIÓN:</b></color></align>\n";

        for (int i = 0; i < equationHistory.Count; i++)
        {
            var attempt = equationHistory[i];

            // Icono y color según resultado
            string statusIcon = attempt.wasBalanced ? "" : "";
            string statusText = attempt.wasBalanced ? "BALANCEADA" : "NO BALANCEADA";
            string statusColor = attempt.wasBalanced ? "#2E8B57" : "#8A2BE2"; // Verde oscuro o Lila

            // Formato de tiempo
            string tiempo = attempt.wasBalanced ?
                $"{attempt.timeTaken:F1}s" : "Tiempo agotado";

            // ✅ ENCABEZADO DE ECUACIÓN (NEGRO para número, COLOR para estado)
            report += $"<align=left><color=black><b>{i + 1}.</b></color> {statusIcon} <color={statusColor}><b>{statusText}</b></color></align>\n";

            // ✅ INFORMACIÓN ESPECÍFICA (NEGRO para etiquetas, COLOR para datos)
            report += $"<align=left><color=black><b>Ecuación:</b></color> <color=#8A2BE2>{attempt.equation}</color></align>\n";
            report += $"<align=left>";
            report += $"<color=black><b>Tipo:</b></color> <color=#2E8B57>{attempt.equationType}</color>\n";
            report += $"<color=black><b>Tiempo:</b></color> <color=#8A2BE2>{tiempo}</color>\n";
            report += $"<color=black><b>Fecha:</b></color> <color=#2E8B57>{attempt.timestamp}</color>";
            report += "</align>\n";

            // Separador (solo si no es la última) - ❌ FECHA ELIMINADA
            if (i < equationHistory.Count - 1)
            {
                report += "<align=center><color=blue>────────────</color></align>\n";
            }
            else
            {
                report += "\n";
            }
        }

        // ✅ LÍNEA SEPARADORA ANTES DE PUNTUACIÓN
        report += "<color=blue>────────────────────────────</color>\n";

        // ✅ PUNTUACIÓN FINAL (AZUL para título, LILA para puntuación)
        int puntuacion = CalculateScore();
        report += "<align=center>";
        report += $"<color=blue><b>PUNTUACIÓN FINAL:</b></color> <color=#8A2BE2><b>{puntuacion}/100</b></color>\n";

        // ✅ MENSAJE DE EVALUACIÓN (COLORES SEGÚN PUNTUACIÓN)
        string evaluacion = "";
        string colorEvaluacion = "";

        if (puntuacion >= 90)
        {
            evaluacion = "¡EXCELENTE DESEMPEÑO! ";
            colorEvaluacion = "#2E8B57"; // Verde oscuro
        }
        else if (puntuacion >= 70)
        {
            evaluacion = "BUEN DESEMPEÑO ";
            colorEvaluacion = "#8A2BE2"; // Lila
        }
        else if (puntuacion >= 50)
        {
            evaluacion = "DESEMPEÑO REGULAR ";
            colorEvaluacion = "#FFA500"; // Naranja (para mantener contraste)
        }
        else
        {
            evaluacion = "NECESITAS MÁS PRÁCTICA ";
            colorEvaluacion = "#8A2BE2"; // Lila
        }

        report += $"<color={colorEvaluacion}><b>{evaluacion}</b></color>";
        report += "</align>";

        return report;
    }

    // AÑADE ESTE MÉTODO PARA CALCULAR PUNTUACIÓN
    private int CalculateScore()
    {
        if (equationHistory.Count == 0) return 0;

        int total = equationHistory.Count;
        int balanced = equationHistory.Count(a => a.wasBalanced);

        // 70% por precisión + 30% por eficiencia
        float precision = (balanced / (float)total) * 70f;

        float eficiencia = 0f;
        if (balanced > 0)
        {
            float avgTime = equationHistory.Where(a => a.wasBalanced).Average(a => a.timeTaken);
            eficiencia = Mathf.Max(0, (1 - Mathf.Clamp(avgTime / 60f, 0f, 1f)) * 30f);
        }

        return Mathf.RoundToInt(precision + eficiencia);
    }

    // --- Sistema Químico ---
    private void StartNewChemicalEquation()
    {
        equationBalanced = false; // ← Resetear estado de balance
        currentEquation = ReactionManager.Instance.GetRandomEquation();
        if (currentEquation == null)
        {
            Debug.LogError("No se pudo obtener ecuación aleatoria");
            return;
        }

        AssignVariablesToCompounds();
        UpdateChemicalEquationUI();
        ResetCoefficients();
        UpdateVariableDisplays();
        StartEquationTracking();
    }
    // Método para iniciar el tracking de una ecuación
    private void StartEquationTracking()
    {
        equationStartTime = Time.time;
        attemptsCount = 0;
    }

    private void AssignVariablesToCompounds()
    {
        variableAssignments.Clear();

        // Reactivos (A, B, C)
        for (int i = 0; i < currentEquation.reactants.Count; i++)
        {
            char variable = (char)('A' + i);
            variableAssignments[variable] = currentEquation.reactants[i].formula;
        }

        // Productos (D, E, F)
        for (int i = 0; i < currentEquation.products.Count; i++)
        {
            char variable = (char)('D' + i);
            variableAssignments[variable] = currentEquation.products[i].formula;
        }
    }

    private void UpdateChemicalEquationUI()
    {
        // 1. Obtener el tipo de reacción en mayúsculas
        string reactionType = currentEquation.reactionType.ToUpper();

        // 2. Construir la ecuación sin placeholders
        string equationText = "";

        // Reactivos
        for (int i = 0; i < currentEquation.reactants.Count; i++)
        {
            equationText += currentEquation.reactants[i].formula + " + ";
        }
        equationText = equationText.TrimEnd(' ', '+') + " → ";

        // Productos
        for (int i = 0; i < currentEquation.products.Count; i++)
        {
            equationText += currentEquation.products[i].formula + " + ";
        }
        equationText = equationText.TrimEnd(' ', '+');

        // 3. Formato final centrado con jerarquía visual
        GameManager.Instance.UI_Messages.richText = true;
        GameManager.Instance.UI_Messages.text =
            $"<align=\"center\">" +
            $"<color=#000000>Tipo de ecuación</color>\n" +
            $"<b>{reactionType}</b>\n" +
            $"<color=#000000>Ecuación</color>\n" +
            $"{equationText}" +
            $"</align>";
    }

    private void UpdateVariableDisplays()
    {
        Transform valuesParent = GameManager.Instance.MathematicsValues.transform;
        int activeReactants = currentEquation.reactants.Count;
        int emptySlots = 3 - activeReactants; // 0, 1 o 2 espacios vacíos

        // 1. Resetear todos los elementos
        for (int i = 0; i < valuesParent.childCount; i++)
            valuesParent.GetChild(i).gameObject.SetActive(false);

        foreach (var keypad in Keypads) keypad?.SetActive(false);
        foreach (var display in PasscodeDisplays) display?.SetActive(false);

        // 2. Procesar REACTIVOS (A, B, C)
        for (int slot = 0; slot < 3; slot++)
        {
            bool isActive = slot < activeReactants;
            int uiIndex = slot * 2; // Índice para fórmula/signo

            if (isActive)
            {
                // --- FÓRMULA QUÍMICA ---
                TextMeshPro formulaText = valuesParent.GetChild(uiIndex).GetComponent<TextMeshPro>();
                formulaText.richText = true;
                formulaText.text = currentEquation.reactants[slot].formula;
                formulaText.gameObject.SetActive(true);
                formulaText.transform.localPosition += new Vector3(0.5236f * emptySlots, 0, 0);

                // --- DISPLAY NUMÉRICO (POSICIONES CORREGIDAS) ---
                if (slot < PasscodeDisplays.Count)
                {
                    PasscodeDisplays[slot].SetActive(true);
                    Vector3 displayPos = PasscodeDisplays[slot].transform.localPosition;

                    if (emptySlots == 1) // 1 espacio vacío (ej: A + B → ...)
                    {
                        displayPos.x = -0.021f;
                        displayPos.z = -0.877f;
                    }
                    else if (emptySlots == 2) // 2 espacios vacíos (ej: A → ...)
                    {
                        displayPos.x = -0.922f;
                        displayPos.z = -0.9077f;
                    }

                    PasscodeDisplays[slot].transform.localPosition = displayPos;
                }

                // --- KEYPAD ---
                if (slot < Keypads.Count)
                {
                    Keypads[slot].SetActive(true);
                    Vector3 keypadPos = Keypads[slot].transform.localPosition;

                    if (emptySlots == 1) // 1 espacio vacío
                    {
                        keypadPos.x = -0.247f;
                        keypadPos.z = -0.921f;
                    }
                    else if (emptySlots == 2) // 2 espacios vacíos
                    {
                        keypadPos.x = -1.163f;
                        keypadPos.z = -0.939f;
                    }

                    Keypads[slot].transform.localPosition = keypadPos;
                }

                // --- SIGNO "+" ---
                if (slot < activeReactants - 1)
                {
                    GameObject plusSign = valuesParent.GetChild(uiIndex + 1).gameObject;
                    plusSign.SetActive(true);
                    plusSign.transform.localPosition += new Vector3(0.5236f * emptySlots, 0, 0);
                }
            }
        }

        // 3. FLECHA (→) - POSICIÓN FIJA (índice 5)
        valuesParent.GetChild(5).gameObject.SetActive(true);

        // 4. PRODUCTOS (D, E, F) - POSICIONES FIJAS
        for (int slot = 0; slot < currentEquation.products.Count; slot++)
        {
            int uiIndex = 6 + slot * 2;
            TextMeshPro formulaText = valuesParent.GetChild(uiIndex).GetComponent<TextMeshPro>();
            formulaText.text = currentEquation.products[slot].formula;
            formulaText.gameObject.SetActive(true);

            int keypadIndex = 3 + slot;
            if (keypadIndex < Keypads.Count) Keypads[keypadIndex].SetActive(true);
            if (keypadIndex < PasscodeDisplays.Count) PasscodeDisplays[keypadIndex].SetActive(true);

            if (slot < currentEquation.products.Count - 1)
            {
                valuesParent.GetChild(uiIndex + 1).gameObject.SetActive(true);
            }
        }
    }

    private void ResetCoefficients()
    {
        InitializeKeypadValues(); // Reutilizamos esta función para resetear todo

        Debug.Log("Coeficientes reseteados: " +
                 $"A={A}, B={B}, C={C}, D={D}, E={E}, F={F}");
    }

    // --- Keypads y validación ---
    private void UpdateKeypadValue(char variable, int value)
    {
        // Si ya está balanceada, ignorar cambios en keypads
        if (equationBalanced) return;

        if (!keypadValues.ContainsKey(variable))
        {
            GameManager.Instance.UI_Messages.text += $"\nERROR: Variable {variable} no existe";
            return;
        }

        keypadValues[variable] = value;
        UpdateCoefficientVariable(variable, value);
        // AÑADE ESTO: Registrar intento cada vez que se cambia un valor
        if (!equationBalanced)
        {
            attemptsCount++;
        }

        // Actualizar la interfaz de usuario
        UpdateKeypadsStatusMessage();

        // Verificar balance siempre (ya no hay distinción por modo)
        CheckChemicalBalance();
    }

    private void UpdateKeypadsStatusMessage()
    {
        // No actualizar mensajes si la ecuación ya está balanceada
        if (equationBalanced) return;
        // 1. Crear el mensaje de estado limpio
        string statusMessage = "[Coeficientes Actuales]\n";
        statusMessage += $"Reactivos: A={keypadValues['A']}  B={keypadValues['B']}  C={keypadValues['C']}\n";
        statusMessage += $"Productos: D={keypadValues['D']}  E={keypadValues['E']}  F={keypadValues['F']}";

        // 2. Obtener el texto actual sin el estado previo
        string currentText = GameManager.Instance.UI_Messages.text;
        int lastStatusIndex = currentText.IndexOf("[Coeficientes Actuales]");

        string newText = lastStatusIndex >= 0
            ? currentText.Substring(0, lastStatusIndex)
            : currentText;

        // 3. Limitar el historial de mensajes
        string[] messageLines = newText.Split('\n');
        if (messageLines.Length > 8) // Mantener solo las últimas 8 líneas
        {
            newText = string.Join("\n", messageLines.Skip(messageLines.Length - 8));
        }

        // 4. Actualizar UI con el nuevo estado
        GameManager.Instance.UI_Messages.text = $"{newText.Trim()}\n\n{statusMessage}";
    }

    private void UpdateCoefficientVariable(char variable, int value)
    {
        switch (variable)
        {
            case 'A': A = value; break;
            case 'B': B = value; break;
            case 'C': C = value; break;
            case 'D': D = value; break;
            case 'E': E = value; break;
            case 'F': F = value; break;
            default:
                Debug.LogError($"Variable no reconocida en UpdateCoefficientVariable: {variable}");
                break;
        }
    }
    private void CheckChemicalBalance()
    {
        // Si ya está balanceada, no hacer nada
        if (equationBalanced) return;

        // 1. Inicializar mensaje de diagnóstico (sin coeficientes)
        string debugMessage = "";

        // 2. Verificar ecuación existente
        if (currentEquation == null)
        {
            return;
        }

        // 3. Inicializar diccionarios
        Dictionary<string, int> reactantsAtoms = new Dictionary<string, int>();
        Dictionary<string, int> productsAtoms = new Dictionary<string, int>();

        // 4. Procesar reactivos (A, B, C)
        debugMessage += "Reactivos:\n";
        for (int i = 0; i < currentEquation.reactants.Count; i++)
        {
            char variable = (char)('A' + i);
            int coefficient = keypadValues.ContainsKey(variable) ? keypadValues[variable] : 1;

            debugMessage += $"{variable}={coefficient}*{currentEquation.reactants[i].formula}\n";
            AddCompoundAtoms(currentEquation.reactants[i], coefficient, reactantsAtoms);
        }

        // 5. Procesar productos (D, E, F)
        debugMessage += "Productos:\n";
        for (int i = 0; i < currentEquation.products.Count; i++)
        {
            char variable = (char)('D' + i);
            int coefficient = keypadValues.ContainsKey(variable) ? keypadValues[variable] : 1;

            debugMessage += $"{variable}={coefficient}*{currentEquation.products[i].formula}\n";
            AddCompoundAtoms(currentEquation.products[i], coefficient, productsAtoms);
        }

        // 6. Mostrar conteo de átomos
        debugMessage += "Átomos en reactivos:\n";
        foreach (var atom in reactantsAtoms)
            debugMessage += $"{atom.Key}:{atom.Value}\n";

        debugMessage += "Átomos en productos:\n";
        foreach (var atom in productsAtoms)
            debugMessage += $"{atom.Key}:{atom.Value}\n";

        // 7. Comparar
        bool isBalanced = true;
        foreach (var atom in reactantsAtoms)
        {
            if (!productsAtoms.ContainsKey(atom.Key) || productsAtoms[atom.Key] != atom.Value)
            {
                isBalanced = false;
                break;
            }
        }

        // Verificar también átomos que solo estén en productos
        foreach (var atom in productsAtoms)
        {
            if (!reactantsAtoms.ContainsKey(atom.Key))
            {
                isBalanced = false;
                break;
            }
        }

        // 8. Resultado final
        // Modifica la sección de ecuación balanceada
        if (isBalanced)
        {
            equationBalanced = true;

            // ✅ MENSAJE ORIGINAL (NO MODIFICAR)
            GameManager.Instance.UI_Messages.text = "<align=center>¡¡ ECUACIÓN BALANCEADA !!\n" +
                                                 "<color=#000000><b>!!haz un gesto para salir!!</b></color></align>";

            // ✅ COMPORTAMIENTO ORIGINAL: Activar gesto de salida
            GameManager.Instance.LeftThumbsUp.gameObject.SetActive(true);
            GameManager.Instance.Timer.enabled = false;
            StopAllCoroutines();

            if (victorySound != null && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(victorySound);
            }
            SaveEquationResult(true);

            // ❌ ELIMINAR la llamada a SalirModoYMostrarReporte()
            // ✅ Solo guardar datos y mostrar gesto de salida
        }
        else
        {
            GameManager.Instance.UI_Messages.text = debugMessage;
        }

    }
    private void AddCompoundAtoms(ReactionManager.SerializableCompound compound, int coefficient, Dictionary<string, int> targetDict)
    {
        if (compound.composition == null)
        {
            GameManager.Instance.UI_Messages.text += "\nERROR: Composición nula";
            return;
        }

        foreach (var atom in compound.composition)
        {
            if (targetDict.ContainsKey(atom.atom))
                targetDict[atom.atom] += coefficient * atom.count;
            else
                targetDict[atom.atom] = coefficient * atom.count;
        }
    }

    // --- Métodos auxiliares ---
    private void DisableSockets()
    {
        foreach (var socket in Sockets)
        {
            if (socket != null)
            {
                socket.SetActive(false);
                socket.GetComponent<XRSocketInteractor>().enabled = false;
            }
        }
    }

    private void EnableSockets()
    {
        foreach (var socket in Sockets)
        {
            if (socket != null)
            {
                socket.SetActive(true);
                socket.GetComponent<XRSocketInteractor>().enabled = true;
            }
        }
    }

    public void RestartScene()
    {
        equationBalanced = false; // ← Resetear estado al reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        KeypadLock.OnKeypadValueChanged -= UpdateKeypadValue;    // A
        KeypadLock2.OnKeypadValueChanged -= UpdateKeypadValue;   // B
        KeypadLock3.OnKeypadValueChanged -= UpdateKeypadValue;   // C
        KeypadLock4.OnKeypadValueChanged -= UpdateKeypadValue;   // D
        KeypadLock5.OnKeypadValueChanged -= UpdateKeypadValue;   // E
        KeypadLock6.OnKeypadValueChanged -= UpdateKeypadValue;   // F
    }

}