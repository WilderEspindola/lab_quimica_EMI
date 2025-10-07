using UnityEngine;

public class ParticleOxigeno : MonoBehaviour
{
    [Header("Configuración de Partículas")]
    public ParticleSystem targetParticleSystem;

    [Header("Referencia UI")]
    public GameObject reportButton;

    [Header("Configuración de Sonido")]
    public AudioClip gasReleaseSound;
    public AudioSource gasAudioSource;
    [Range(0, 1)] public float gasVolume = 0.7f;

    [Header("Fuentes de Datos")]
    public DualPartButton pressureVolumeSource; // Botón principal para referencia
    public ParticleControllerFire temperatureSource;

    [Header("Límite de Presión")]
    public float pressureLimit = 65f;

    [Header("Configuración de Velocidad con Fuego")]
    public float speedIncreaseRate = 0.04f;
    public float speedInterval = 1f;

    // Propiedades solo para obtener los datos
    public float CurrentPressure { get; private set; }
    public float CurrentVolume { get; private set; }
    public float CurrentTemperature { get; private set; }

    // ✅ NUEVO: Sistema de Reportes
    [Header("Sistema de Reportes")]
    public ReportePostPractica reporteSystem;

    private float intervaloMuestreo = 2.0f; // Tomar muestra cada 2 segundos
    private float temporizadorMuestreo = 0f;

    private float speedTimer = 0f;
    private ParticleSystem.MainModule particleMain;
    private float initialSpeed;

    private void Update()
    {
        // Solo obtener los datos de las fuentes originales
        if (pressureVolumeSource != null)
        {
            CurrentPressure = pressureVolumeSource.GetCurrentPressure();
            CurrentVolume = pressureVolumeSource.GetCurrentVolume();
        }

        if (temperatureSource != null)
        {
            CurrentTemperature = temperatureSource.GetCurrentTemperature();
            ControlParticleSpeed();
        }

        CheckPressureLimit();

        // ✅ NUEVO: Toma de muestras para reportes
        if (targetParticleSystem != null && targetParticleSystem.isPlaying && reporteSystem != null)
        {
            temporizadorMuestreo += Time.deltaTime;
            if (temporizadorMuestreo >= intervaloMuestreo)
            {
               // reporteSystem.TomarMuestra("OXIGENO");
                temporizadorMuestreo = 0f;
            }
        }
    }

    private void ControlParticleSpeed()
    {
        if (targetParticleSystem != null && targetParticleSystem.isPlaying)
        {
            speedTimer += Time.deltaTime;
            if (speedTimer >= speedInterval)
            {
                if (IsFireActive())
                {
                    IncreaseParticleSpeed();
                }
                else
                {
                    DecreaseParticleSpeed();
                }
                speedTimer = 0f;
            }
        }
        else
        {
            speedTimer = 0f;
        }
    }

    private void IncreaseParticleSpeed()
    {
        float currentSpeed = particleMain.startSpeed.constant;
        particleMain.startSpeed = currentSpeed + speedIncreaseRate;
    }

    private void DecreaseParticleSpeed()
    {
        float currentSpeed = particleMain.startSpeed.constant;
        float newSpeed = currentSpeed - speedIncreaseRate;
        if (newSpeed < initialSpeed) newSpeed = initialSpeed;
        particleMain.startSpeed = newSpeed;
    }

    private bool IsFireActive()
    {
        return temperatureSource != null && temperatureSource.IsFireActive;
    }

    private void CheckPressureLimit()
    {
        if (targetParticleSystem != null && targetParticleSystem.isPlaying)
        {
            if (CurrentPressure > pressureLimit)
            {
                Debug.Log($"Presión demasiado alta ({CurrentPressure:0.00} atm > {pressureLimit} atm). Deteniendo partículas.");
                StopParticles();
            }
        }
    }

    private void Start()
    {
        if (reportButton != null) reportButton.SetActive(false);

        if (gasAudioSource != null && gasReleaseSound != null)
        {
            gasAudioSource.clip = gasReleaseSound;
            gasAudioSource.loop = true;
            gasAudioSource.volume = gasVolume;
        }

        if (targetParticleSystem != null)
        {
            particleMain = targetParticleSystem.main;
            initialSpeed = particleMain.startSpeed.constant;
        }
    }

    public void StartParticles()
    {
        if (targetParticleSystem != null)
        {
            if (CurrentPressure > pressureLimit)
            {
                Debug.LogWarning($"No se pueden iniciar partículas. Presión demasiado alta: {CurrentPressure:0.00} atm");
                return;
            }

            if (particleMain.startSpeed.mode == ParticleSystemCurveMode.Constant)
            {
                particleMain.startSpeed = initialSpeed;
            }

            targetParticleSystem.Play();
            speedTimer = 0f;

            if (reportButton != null) reportButton.SetActive(true);
            if (gasAudioSource != null && !gasAudioSource.isPlaying) gasAudioSource.Play();

            // ✅ NUEVO: Notificar inicio de práctica al sistema de reportes
            if (reporteSystem != null)
            {
                reporteSystem.IniciarPractica("OXIGENO");

                // Registrar evento de inicio
                reporteSystem.RegistrarEventoPractica("OXIGENO", "GAS_INICIADO",
                    $"Oxígeno liberado. Presión inicial: {CurrentPressure:0.0} atm");
            }
        }
    }

    public void StopParticles()
    {
        if (targetParticleSystem != null)
        {
            targetParticleSystem.Stop();

            if (particleMain.startSpeed.mode == ParticleSystemCurveMode.Constant)
            {
                particleMain.startSpeed = initialSpeed;
            }

            speedTimer = 0f;
            if (reportButton != null) reportButton.SetActive(false);
            if (gasAudioSource != null) gasAudioSource.Stop();

            // ✅ NUEVO: Notificar fin de práctica al sistema de reportes
            if (reporteSystem != null)
            {
                reporteSystem.FinalizarPractica("OXIGENO");

                // Registrar evento de fin
                reporteSystem.RegistrarEventoPractica("OXIGENO", "GAS_DETENIDO",
                    $"Oxígeno detenido. Presión final: {CurrentPressure:0.0} atm");
            }
        }
    }
}